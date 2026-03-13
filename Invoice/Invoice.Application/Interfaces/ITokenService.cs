using System.Collections.Generic;

namespace Invoice.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string userId, string userName, IList<string> roles);
    }
}
