using System.Collections.Generic;
using System.Threading.Tasks;

namespace Invoice.Application.Interfaces
{
    public interface IIdentityService
    {
        Task<(bool Result, string UserId, IList<string> Roles)> CheckPasswordAndGetRolesAsync(string userName, string password);
    }
}
