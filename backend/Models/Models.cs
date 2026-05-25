namespace ChessATM.Models;

public class Account
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string HolderName { get; set; } = string.Empty;
    public decimal CheckingBalance { get; set; }
    public decimal SavingsBalance { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string AccountSource { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BalanceAfterChecking { get; set; }
    public decimal BalanceAfterSavings { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Request DTOs
public class ValidatePinRequest
{
    public string CardNumber { get; set; } = string.Empty;
    public string Pin { get; set; } = string.Empty;
}

public class WithdrawRequest
{
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
}

public class DepositRequest
{
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
}

public class TransferRequest
{
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Direction { get; set; } = string.Empty; // "TO_SAVINGS" or "TO_CHECKING"
}

// Response DTOs
public class AuthResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Account? Account { get; set; }
}

public class OperationResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal? NewCheckingBalance { get; set; }
    public decimal? NewSavingsBalance { get; set; }
}
