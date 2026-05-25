using MySql.Data.MySqlClient;
using ChessATM.Models;
using System.Security.Cryptography;
using System.Text;

namespace ChessATM.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found.");
    }

    private MySqlConnection GetConnection() => new MySqlConnection(_connectionString);

    private static string HashPin(string pin)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin));
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }

    public async Task<Account?> ValidatePin(string cardNumber, string pin)
    {
        var hashedPin = HashPin(pin);
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new MySqlCommand(
            "SELECT id, card_number, holder_name, checking_balance, savings_balance, created_at " +
            "FROM accounts WHERE card_number = @card AND pin = @pin",
            conn);
        cmd.Parameters.AddWithValue("@card", cardNumber);
        cmd.Parameters.AddWithValue("@pin", hashedPin);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Account
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                CardNumber = reader.GetString(reader.GetOrdinal("card_number")),
                HolderName = reader.GetString(reader.GetOrdinal("holder_name")),
                CheckingBalance = reader.GetDecimal(reader.GetOrdinal("checking_balance")),
                SavingsBalance = reader.GetDecimal(reader.GetOrdinal("savings_balance")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
            };
        }
        return null;
    }

    public async Task<Account?> GetAccount(int accountId)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new MySqlCommand(
            "SELECT id, card_number, holder_name, checking_balance, savings_balance, created_at " +
            "FROM accounts WHERE id = @id",
            conn);
        cmd.Parameters.AddWithValue("@id", accountId);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Account
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                CardNumber = reader.GetString(reader.GetOrdinal("card_number")),
                HolderName = reader.GetString(reader.GetOrdinal("holder_name")),
                CheckingBalance = reader.GetDecimal(reader.GetOrdinal("checking_balance")),
                SavingsBalance = reader.GetDecimal(reader.GetOrdinal("savings_balance")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
            };
        }
        return null;
    }

    public async Task<OperationResponse> Withdraw(int accountId, decimal amount)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();
        using var transaction = await conn.BeginTransactionAsync();

        try
        {
            // Get current balance
            var getCmd = new MySqlCommand("SELECT checking_balance, savings_balance FROM accounts WHERE id = @id FOR UPDATE", conn, transaction);
            getCmd.Parameters.AddWithValue("@id", accountId);
            using var reader = await getCmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return new OperationResponse { Success = false, Message = "Account not found." };

            var checking = reader.GetDecimal(reader.GetOrdinal("checking_balance"));
            var savings = reader.GetDecimal(reader.GetOrdinal("savings_balance"));
            reader.Close();

            if (amount <= 0)
                return new OperationResponse { Success = false, Message = "Amount must be greater than zero." };

            if (checking < amount)
                return new OperationResponse { Success = false, Message = "Insufficient funds in checking account." };

            var newChecking = checking - amount;

            // Update balance
            var updateCmd = new MySqlCommand("UPDATE accounts SET checking_balance = @bal WHERE id = @id", conn, transaction);
            updateCmd.Parameters.AddWithValue("@bal", newChecking);
            updateCmd.Parameters.AddWithValue("@id", accountId);
            await updateCmd.ExecuteNonQueryAsync();

            // Record transaction
            await RecordTransaction(conn, transaction, accountId, "WITHDRAW", amount, "CHECKING",
                $"ATM Withdrawal", newChecking, savings);

            await transaction.CommitAsync();
            return new OperationResponse { Success = true, Message = "Withdrawal successful.", NewCheckingBalance = newChecking, NewSavingsBalance = savings };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OperationResponse> Deposit(int accountId, decimal amount)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();
        using var transaction = await conn.BeginTransactionAsync();

        try
        {
            var getCmd = new MySqlCommand("SELECT checking_balance, savings_balance FROM accounts WHERE id = @id FOR UPDATE", conn, transaction);
            getCmd.Parameters.AddWithValue("@id", accountId);
            using var reader = await getCmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return new OperationResponse { Success = false, Message = "Account not found." };

            var checking = reader.GetDecimal(reader.GetOrdinal("checking_balance"));
            var savings = reader.GetDecimal(reader.GetOrdinal("savings_balance"));
            reader.Close();

            if (amount <= 0)
                return new OperationResponse { Success = false, Message = "Amount must be greater than zero." };

            var newChecking = checking + amount;

            var updateCmd = new MySqlCommand("UPDATE accounts SET checking_balance = @bal WHERE id = @id", conn, transaction);
            updateCmd.Parameters.AddWithValue("@bal", newChecking);
            updateCmd.Parameters.AddWithValue("@id", accountId);
            await updateCmd.ExecuteNonQueryAsync();

            await RecordTransaction(conn, transaction, accountId, "DEPOSIT", amount, "CHECKING",
                $"ATM Deposit", newChecking, savings);

            await transaction.CommitAsync();
            return new OperationResponse { Success = true, Message = "Deposit successful.", NewCheckingBalance = newChecking, NewSavingsBalance = savings };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OperationResponse> Transfer(int accountId, decimal amount, string direction)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();
        using var transaction = await conn.BeginTransactionAsync();

        try
        {
            var getCmd = new MySqlCommand("SELECT checking_balance, savings_balance FROM accounts WHERE id = @id FOR UPDATE", conn, transaction);
            getCmd.Parameters.AddWithValue("@id", accountId);
            using var reader = await getCmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return new OperationResponse { Success = false, Message = "Account not found." };

            var checking = reader.GetDecimal(reader.GetOrdinal("checking_balance"));
            var savings = reader.GetDecimal(reader.GetOrdinal("savings_balance"));
            reader.Close();

            if (amount <= 0)
                return new OperationResponse { Success = false, Message = "Amount must be greater than zero." };

            decimal newChecking, newSavings;
            string txType, description, source;

            if (direction == "TO_SAVINGS")
            {
                if (checking < amount)
                    return new OperationResponse { Success = false, Message = "Insufficient funds in checking account." };
                newChecking = checking - amount;
                newSavings = savings + amount;
                txType = "TRANSFER_TO_SAVINGS";
                description = "Transfer: Checking → Savings";
                source = "CHECKING";
            }
            else if (direction == "TO_CHECKING")
            {
                if (savings < amount)
                    return new OperationResponse { Success = false, Message = "Insufficient funds in savings account." };
                newChecking = checking + amount;
                newSavings = savings - amount;
                txType = "TRANSFER_TO_CHECKING";
                description = "Transfer: Savings → Checking";
                source = "SAVINGS";
            }
            else
            {
                return new OperationResponse { Success = false, Message = "Invalid transfer direction." };
            }

            var updateCmd = new MySqlCommand(
                "UPDATE accounts SET checking_balance = @chk, savings_balance = @sav WHERE id = @id",
                conn, transaction);
            updateCmd.Parameters.AddWithValue("@chk", newChecking);
            updateCmd.Parameters.AddWithValue("@sav", newSavings);
            updateCmd.Parameters.AddWithValue("@id", accountId);
            await updateCmd.ExecuteNonQueryAsync();

            await RecordTransaction(conn, transaction, accountId, txType, amount, source, description, newChecking, newSavings);

            await transaction.CommitAsync();
            return new OperationResponse { Success = true, Message = "Transfer successful.", NewCheckingBalance = newChecking, NewSavingsBalance = newSavings };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Transaction>> GetTransactionHistory(int accountId, int limit = 50)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();

        var cmd = new MySqlCommand(
            "SELECT id, account_id, transaction_type, amount, account_source, description, " +
            "balance_after_checking, balance_after_savings, created_at " +
            "FROM transactions WHERE account_id = @id ORDER BY created_at DESC LIMIT @limit",
            conn);
        cmd.Parameters.AddWithValue("@id", accountId);
        cmd.Parameters.AddWithValue("@limit", limit);

        var results = new List<Transaction>();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new Transaction
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                AccountId = reader.GetInt32(reader.GetOrdinal("account_id")),
                TransactionType = reader.GetString(reader.GetOrdinal("transaction_type")),
                Amount = reader.GetDecimal(reader.GetOrdinal("amount")),
                AccountSource = reader.GetString(reader.GetOrdinal("account_source")),
                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
                BalanceAfterChecking = reader.GetDecimal(reader.GetOrdinal("balance_after_checking")),
                BalanceAfterSavings = reader.GetDecimal(reader.GetOrdinal("balance_after_savings")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
            });
        }
        return results;
    }

    private static async Task RecordTransaction(
        MySqlConnection conn,
        MySqlTransaction transaction,
        int accountId,
        string type,
        decimal amount,
        string source,
        string description,
        decimal balanceAfterChecking,
        decimal balanceAfterSavings)
    {
        var cmd = new MySqlCommand(
            "INSERT INTO transactions (account_id, transaction_type, amount, account_source, description, balance_after_checking, balance_after_savings) " +
            "VALUES (@accId, @type, @amount, @source, @desc, @balChk, @balSav)",
            conn, transaction);
        cmd.Parameters.AddWithValue("@accId", accountId);
        cmd.Parameters.AddWithValue("@type", type);
        cmd.Parameters.AddWithValue("@amount", amount);
        cmd.Parameters.AddWithValue("@source", source);
        cmd.Parameters.AddWithValue("@desc", description);
        cmd.Parameters.AddWithValue("@balChk", balanceAfterChecking);
        cmd.Parameters.AddWithValue("@balSav", balanceAfterSavings);
        await cmd.ExecuteNonQueryAsync();
    }
}
