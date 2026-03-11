using System.Threading.Tasks;

namespace Intraverse.Common.Services
{
    public interface IUserTokenService
    {
        Task<string> GetUserTokenAsync(object user);
    }
}