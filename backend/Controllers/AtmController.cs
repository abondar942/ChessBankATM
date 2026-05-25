using Microsoft.AspNetCore.Mvc;
using ChessATM.Data;
using ChessATM.Models;

namespace ChessATM.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AtmController : ControllerBase
{
    private readonly DatabaseService _db;

    public AtmController(DatabaseService db)
    {
        _db = db;
    }

    // POST /api/atm/validate-pin
    [HttpPost("validate-pin")]
    public async Task<IActionResult> ValidatePin([FromBody] ValidatePinRequest request)
    {
        try
        {
            var account = await _db.ValidatePin(request.CardNumber, request.Pin);
            if (account == null)
                return Ok(new AuthResponse { Success = false, Message = "Invalid card number or PIN." });

            return Ok(new AuthResponse { Success = true, Message = "Authentication successful.", Account = account });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new AuthResponse { Success = false, Message = $"Server error: {ex.Message}" });
        }
    }

    // GET /api/atm/account/{id}
    [HttpGet("account/{id}")]
    public async Task<IActionResult> GetAccount(int id)
    {
        try
        {
            var account = await _db.GetAccount(id);
            if (account == null)
                return NotFound(new { message = "Account not found." });

            return Ok(account);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Server error: {ex.Message}" });
        }
    }

    // POST /api/atm/withdraw
    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest request)
    {
        try
        {
            var result = await _db.Withdraw(request.AccountId, request.Amount);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new OperationResponse { Success = false, Message = $"Server error: {ex.Message}" });
        }
    }

    // POST /api/atm/deposit
    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request)
    {
        try
        {
            var result = await _db.Deposit(request.AccountId, request.Amount);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new OperationResponse { Success = false, Message = $"Server error: {ex.Message}" });
        }
    }

    // POST /api/atm/transfer
    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
    {
        try
        {
            var result = await _db.Transfer(request.AccountId, request.Amount, request.Direction);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new OperationResponse { Success = false, Message = $"Server error: {ex.Message}" });
        }
    }

    // GET /api/atm/transactions/{accountId}
    [HttpGet("transactions/{accountId}")]
    public async Task<IActionResult> GetTransactions(int accountId, [FromQuery] int limit = 50)
    {
        try
        {
            var transactions = await _db.GetTransactionHistory(accountId, limit);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Server error: {ex.Message}" });
        }
    }
}
