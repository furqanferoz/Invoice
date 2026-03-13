using Invoice.Application.Interfaces;
using Invoice.Domain.Entities;
using Invoice.Infrastructure.Data;

namespace Invoice.Infrastructure.Repositories
{
    public class InvoiceRepository : Repository<InvoiceEntity>, IInvoiceRepository
    {
        public InvoiceRepository(AppDbContext context) : base(context)
        {
        }
    }
}
