using System.Threading;
using System.Threading.Tasks;

namespace Invoice.Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
