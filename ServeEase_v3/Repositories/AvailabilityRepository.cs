namespace ServeEase_v3.Repositories
{
    public class AvailabilityRepository:IAvailabilityRepository
    {

        private readonly ApplicationDbContext _context;

        public AvailabilityRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Availability> GetAvailabilitiesByProviderId(int providerId)
        {
            return _context.Availabilities.Where(a => a.ProviderId == providerId).ToList();
        }

        public async Task<Availability> GetAvailabilityByIdAsync(int id)
        {
            return await _context.Availabilities.FindAsync(id);
        }

        public async Task<Availability> GetAvailabilityAsync(int providerId, DateTime availableDate)
        {
            return await _context.Availabilities
                .FirstOrDefaultAsync(a => a.ProviderId == providerId && a.AvailableDate.Date == availableDate.Date);
        }

        public async Task AddAvailabilityAsync(Availability availability)
        {
            await _context.Availabilities.AddAsync(availability);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAvailabilityAsync(Availability availability)
        {
            _context.Availabilities.Update(availability);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAvailabilityAsync(int id)
        {
            var availability = await GetAvailabilityByIdAsync(id);
            if (availability != null)
            {
                _context.Availabilities.Remove(availability);
                await _context.SaveChangesAsync();
            }
        }
    }
}
