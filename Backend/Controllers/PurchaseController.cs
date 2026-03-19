using EnhanzerApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EnhanzerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchaseController : ControllerBase
{
    [HttpPost("submit")]
    public IActionResult SubmitBill([FromBody] PurchaseBill bill)
    {
        // Simple mock submission.
        // In real app, we would save to DB.
        if (bill == null || bill.Items.Count == 0)
        {
            return BadRequest("Bill is empty or invalid.");
        }

        return Ok(new { message = "Purchase bill submitted successfully!", itemCount = bill.Items.Count });
    }
}
