using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Wiremit.Models;
using Wiremit.Services;

[ApiController]
[Route("Wiremit")]
public class TransfersController : Controller
{
    public TransfersController(TransferService transferService)
    {
        // initialize database
        transferService.initialiaseDatabase();
    }

    [HttpGet("health")]
    public async Task<IActionResult> GetHealth(TransferService transferService)
    {
        bool isDatabaseReachable = await transferService.isDatabaseReachable();
        if (isDatabaseReachable != true)
        {
            return StatusCode(503, "Database unreachable");
        }
        else
        {
            return Ok("Database reachable");
        }
    }

    [HttpPost("transfers")]
    public async Task<IActionResult> Transfer(
        [FromBody] Transfer transfer,
        TransferService transferService
    )
    {
        Wiremit.Models.Transaction transaction = new Wiremit.Models.Transaction();

        if (transfer.amount < 10 || transfer.amount > 1000)
        {
            return StatusCode(400, "Enter correct amount");
        }

        bool customerExists = await transferService.GetCustomer(transfer.customerId);
        if (customerExists)
        {
            Console.WriteLine("Customer exists");
        }
        else
        {
            Console.WriteLine("Customer does not exist");
            return StatusCode(400, "Enter correct customer id");
        }

        bool recipientBelongsToCustomer = await transferService.GetCustomerAndRecipient(transfer);
        if (recipientBelongsToCustomer)
        {
            Console.WriteLine("recipient Belongs To Customer");
        }
        else
        {
            Console.WriteLine("recipient does not Belong To Customer");
            return StatusCode(400, "Enter correct recipient id");
        }

        decimal fee = transfer.amount * 0.03m;
        if (fee < 2)
        {
            fee = 2;
        }

        decimal total = transfer.amount + fee;
        string status = "PENDING";
        string createdAt = DateTime.Now.ToString(
            "yyyy-MM-dd HH:MM",
            // "yyyy-MM-dd HH:MM:SS",
            System.Globalization.CultureInfo.InvariantCulture
        );

        Console.WriteLine($"amount: {transfer.amount}");
        Console.WriteLine($"fee: {fee}");
        Console.WriteLine($"total: {total}");
        Console.WriteLine($"status: {status}");
        Console.WriteLine($"createdAt: {createdAt}");

        var rand = new Random();

        transaction.id = rand.Next(5000, 10000).ToString() + "TRANSFERID";
        transaction.customerId = transfer.customerId;
        transaction.recipientId = transfer.recipientId;
        transaction.amount = transfer.amount;
        transaction.fee = fee;
        transaction.total = total;
        transaction.status = status;
        transaction.createdAt = createdAt;

        Console.WriteLine($" transaction.id: {transaction.id}");

        await transferService.Transfer(transaction);
        return StatusCode(201, "Created.");
    }

    [HttpGet("transfers/{id}")]
    public async Task<IActionResult> GetTransfer(string id, TransferService transferService)
    {
        List<Wiremit.Models.Transaction> transfers = await transferService.GetTransfer(id);
        Console.WriteLine($"Transfer count {transfers.Count}");
        if (transfers.Count == 1)
        {
            return Ok(transfers);
        }
        else
        {
            return StatusCode(404, "Transfer doesn't exist");
        }
    }

    [HttpPatch("transfers/{id}/cancel")]
    public async Task<IActionResult> CancelTransfer(string id, TransferService transferService)
    {
        int affectedRows = await transferService.CancelPendingTransfer(id);
        if (affectedRows > 0)
        {
            return StatusCode(200, "Transfer cancelled.");
        }
        else
        {
            return StatusCode(409, "Transfer not pending.");
        }
    }

    [HttpGet("customers/{id:long}/transfers/")]
    [HttpGet("customers/{id:long}/transfers/{status?}")]
    public async Task<IActionResult> GetCustomerTransfers(
        long id,
        TransferService transferService,
        string status = null
    )
    {
        List<Wiremit.Models.Transaction> transfers = await transferService.GetCustomerTransfers(
            id,
            status
        );
        Console.WriteLine($"Transfer count {transfers.Count}");
        if (transfers.Count > 0)
        {
            return Ok(transfers);
        }
        else
        {
            return StatusCode(404, "Transfer doesn't exist");
        }
    }
}
