using System.Threading.Tasks;
using Invoice.Application.Interfaces;
using Invoice.Domain.Entities;

namespace Invoice.Application.UseCases.Invoices
{
    public class CreateInvoiceRequest
    {
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class CreateInvoiceResponse
    {
        public int InvoiceId { get; set; }
        public bool Success { get; set; }
    }

    public class CreateInvoiceUseCase
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateInvoiceUseCase(IInvoiceRepository invoiceRepository, IUnitOfWork unitOfWork)
        {
            _invoiceRepository = invoiceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateInvoiceResponse> ExecuteAsync(CreateInvoiceRequest request)
        {
            var invoice = new InvoiceEntity
            {
                CustomerId = request.CustomerId,
                TotalAmount = request.TotalAmount,
                Status = "Created"
            };

            await _invoiceRepository.AddAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return new CreateInvoiceResponse
            {
                InvoiceId = invoice.Id,
                Success = true
            };
        }
    }
}
