using System.Threading.Tasks;
using ChatHub.Models;

namespace ChatHub.Services
{
    public interface IAdminService
    {
        Task<string?> AuthenticateAsync(string username, string password);
        Task<bool> RegisterAsync(string username, string password);

    }
}
