using Invoice.Domain.Entities;

namespace Invoice.Application.Interfaces
{
    public interface IInvoiceRepository : IRepository<InvoiceEntity>
    {
        // Add specific methods for Invoice if needed, e.g., GetInvoicesByCustomerIdAsync
    }
}
