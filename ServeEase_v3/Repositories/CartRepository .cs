using ServeEase_v3.Models;

namespace ServeEase_v3.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Cart> GetCartItemAsync(int serviceId, string userId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.ServiceId == serviceId && c.UserId == userId);
        }
        public async Task<List<CartItemViewModel>> GetCartItemsAsync(string userId)
        {
            

            var cartItems = await _context.Carts
                .Where(c => c.UserId == userId)
                .Join(
                    _context.Services,
                    cart => cart.ServiceId,
                    service => service.Id,
                    (cart, service) => new CartItemViewModel
                    {
                        CartId = cart.Id,
                        ServiceId = service.Id,
                        ServiceName = service.ServiceName,
                        Price = service.Price,
                        //Quantity = cart.Quantity,
                        SlotId =cart.SlotId,
                        ServiceDate = cart.ServiceDate,
                       
                    })
                .ToListAsync();

            return cartItems;
        }
        //public async Task<List<UserAddress>> GetUserAddressAsync(string UserId)
        //{
        //    User user = _context.Users.Include(u => u.Addresses)
        //                     .FirstOrDefault(u => u.Id == UserId);
        //    return user.Addresses.ToList();
        //}

        public async Task AddCartItemAsync(Cart cartItem)
        {
            await _context.Carts.AddAsync(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCartItemAsync(Cart cartItem)
        {
            _context.Carts.Update(cartItem);
            await _context.SaveChangesAsync();
        }

        //public async Task<Service> GetServiceAsync(int serviceId)
        //{
        //    return await _context.Services
        //        .Include(s => s.Provider)
        //        .FirstOrDefaultAsync(s => s.Id == serviceId);
        //}

        public async Task RemoveFromCartAsync(string userId, int serviceId)
        {
            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ServiceId == serviceId);

            if (cartItem != null)
            {
                _context.Carts.Remove(cartItem);
                await _context.SaveChangesAsync();

            }
        }

        public async Task ClearCartAsync(string userId) 
        {
            var cartItems = _context.Carts.Where(c => c.UserId == userId);
            //_context.Carts.RemoveRange(cartItems);
            foreach (var items in cartItems)
            {
                _context.Carts.Remove(items);
            }
            await _context.SaveChangesAsync();
        }
        public async Task<List<Cart>> GetCartItemsByUserIdAsync(string userId)
        {

            return await _context.Carts
                .Include(c => c.service)  // Include Service details
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }
        //public async Task AddBookingAsync(Booking booking)
        //{
        //    await _context.Bookings.AddAsync(booking);
        //    await _context.SaveChangesAsync();
        //}
    }

}

