using ServeEase_v3.Data;
using Microsoft.EntityFrameworkCore;
namespace ServeEase_v3.Services
{
    public class CategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            return await _context.Services
                .Select(s => s.Category)
                .Distinct()
                .ToListAsync();
        }
    }
}
