using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Invoice.Application.UseCases.Invoices;

namespace Invoice.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly CreateInvoiceUseCase _createInvoiceUseCase;

        public InvoicesController(CreateInvoiceUseCase createInvoiceUseCase)
        {
            _createInvoiceUseCase = createInvoiceUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequest request)
        {
            var response = await _createInvoiceUseCase.ExecuteAsync(request);
            
            if (response.Success)
            {
                return Ok(response);
            }
            
            return BadRequest("Failed to create invoice.");
        }
    }
}
