using ChatHub.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatHub.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ChatHubContext _context;
        public AdminRepository(ChatHubContext context) => _context = context;

        public Task<Admin?> GetByUsernameAsync(string username)
        {
            return _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
        }
        public async Task AddAsync(Admin admin)
        {
            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();
        }
    }
}
