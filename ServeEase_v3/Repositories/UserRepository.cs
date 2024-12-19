using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ServeEase_v3.Repositories
{
    public class UserRepository:IUserRepository
    {
        public readonly ApplicationDbContext _context;
        public readonly UserManager<User> _usermanager;
        public UserRepository(ApplicationDbContext context, UserManager<User> usermanager)
        {
            _context = context;
            _usermanager = usermanager;
        }

        //public async Task<List<UserAddress>> GetUserAddressAsync(string UserId)
        //{
        //    User user = _context.Users.Include(u => u.Addresses)
        //                     .FirstOrDefault(u => u.Id == UserId);
        //    return user.Addresses.ToList();
        //}
        public void AddReview(Review review)
        {
            var existingReview = _context.reviews.FirstOrDefault(r => r.BookingId == review.BookingId);
            if (existingReview != null)
            {
                throw new Exception("You have already submitted a review for this booking.");
            }

            _context.reviews.Add(review);
            _context.SaveChanges();
        }
        public async Task<User> GetUserAsync(String UserId)
        {
            return await _context.Users.Include(u => u.Addresses).FirstOrDefaultAsync(u => u.Id == UserId);
        }
        public async Task UpdateUserAsync(User user)
        {
            var result = await _usermanager.UpdateAsync(user);

        }
        public async Task AddUserAddressAsync(UserAddress address)
        {
            address.Active = true;
            _context.UserAddresses.Add(address);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> AddAddressAsync(UserAddress address)
        {
            await _context.UserAddresses.AddAsync(address);
            return true;
        }

        public async Task<UserAddress> GetAddressAsync(string userId, int id)
        {
            return await _context.UserAddresses
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
        }

        public async Task<List<UserAddress>> GetUserAddressAsync(string userId)
        {
            return await _context.UserAddresses
                .Where(a => a.UserId == userId).ToListAsync();
        }

        public async Task<bool> DeleteAddressAsync(UserAddress address)
        {
            try
            {
                List<Booking> bookings = await _context.Bookings.Where(b => b.BookingAddress == address && b.Status == BookingStatus.confirmed).ToListAsync();
                if (bookings != null)
                {
                    return false;
                }
                _context.UserAddresses.Remove(address);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
