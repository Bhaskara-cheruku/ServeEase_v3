using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ServeEase_v3.Repositories
{
    public class CommonRepository<T> : ICommonRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly DbSet<T> _dbSet;
        public CommonRepository(ApplicationDbContext context,IMemoryCache cache)
        {
            _context = context;
            _dbSet = _context.Set<T>();
            _cache = cache;
        }

        public async Task<List<Slot>> GetSlotByAvailability(int availabilityId)
        {
            return await _context.ServiceSlots.Where(s => s.AvailabilityId == availabilityId && !s.IsBooked).ToListAsync();

        }
    }
}
