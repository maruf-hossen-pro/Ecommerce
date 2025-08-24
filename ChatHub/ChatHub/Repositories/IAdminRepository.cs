using ChatHub.Models;
using System.Threading.Tasks;

namespace ChatHub.Repositories
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByUsernameAsync(string username);
        Task AddAsync(Admin admin);

    }
}
