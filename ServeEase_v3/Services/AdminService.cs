using Microsoft.Extensions.Caching.Memory;
using ServeEase_v3.Data.Migrations;
using ServeEase_v3.Models;

namespace ServeEase_v3.Services
{
    public class AdminService:IAdminService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IMemoryCache _cache;
        private readonly EmailSender _emailSender;
        private readonly NotificationService _notificationService;
        public AdminService(IAdminRepository adminRepository, EmailSender emailSender, IMemoryCache cache, NotificationService notificationService)
        {
            _adminRepository = adminRepository;
            _emailSender = emailSender;
            _cache = cache;
            _notificationService = notificationService;
        }

        public async Task<List<Provider>> GetPendingProviders( )
        {
            return await _adminRepository.GetPendingProviders();
        }
        public async Task ApproveProvider(int ProviderId)
        {
            List<Provider> providers = await GetPendingProviders();
            Provider provider = null;
            foreach (Provider serviceProvider in providers)
            {
                if (serviceProvider.Id == ProviderId)
                {
                    provider = serviceProvider; break;
                }
            }
            if (provider == null)
            {
                throw new KeyNotFoundException("Provider not found.");
            }
            string subject = "Your Provider Application Has Approved";
            string message = $"Dear {provider.User.UserName},\n\nCongratulation you are Aprroved by the Admin for ServeEase Application.";

            await _emailSender.SendEmailAsync(provider.User.Email, subject, message);
            await _adminRepository.ApproveProvider(ProviderId);
        }
        public async Task RejectProviderAsync(RejectProviderViewModel model)
        {
            List<Provider> providers = await GetPendingProviders();
            Provider provider = null;
            foreach (Provider serviceProvider in providers)
            {
                if (serviceProvider.Id == model.ProviderId)
                {
                    provider = serviceProvider; break;
                }
            }
            if (provider == null)
            {
                throw new KeyNotFoundException("Provider not found.");
            }
            string subject = "Your Provider Application Has Been Rejected";
            string message = $"Dear {provider.User.UserName},\n\nWe regret to inform you that your provider application has been rejected for the following reason:\n\n{model.Reason}\n\nThank you for your understanding.\n\nRegards,\nServeEase Team";

            await _emailSender.SendEmailAsync(provider.User.Email, subject, message);

        }

        public async Task<AdminDashboardViewModel> GetDashboardDataAsync()
        {
            return await _adminRepository.GetAllUsers();
        }
        
        public async Task<List<ServiceAdminViewModel>> GetServicesAsync()
        {
            
            var services = await _adminRepository.GetApprovedServicesAsync();

           
            if (services == null || !services.Any())
            {
                return new List<ServiceAdminViewModel>(); 
            }

            
            var availableServices = services.Select(s => new ServiceAdminViewModel
            {
                Id = s.Id,
                ServiceName = s.ServiceName,
                Price = s.Price,
                ProviderName = s.Provider?.User?.UserName ?? "Unknown", 
                BusinessName = s.Provider?.BusinessName ?? "Unknown",
                OriginalPrice = s.OriginalPrice,
                IsActive = s.IsActive,
            }).ToList();

            return availableServices;
        }


        public async Task<bool> UpdatePriceAsync(int serviceId, string actionType, decimal adjustmentValue)
        {
          
            
            List<Service> services = await _adminRepository.GetApprovedServicesAsync();
            
            Service service = new Service();
            foreach(Service servecedata in services)
            {
                if(servecedata.Id == serviceId)
                {
                    service = servecedata;break;
                }
            }
            if (service == null)
            {
                return false; 
            }

         
            if (actionType == "addPrice")
            {
                service.Price += adjustmentValue;
            }
            else if (actionType == "addDiscount")
            {
                if (service.OriginalPrice.HasValue && service.OriginalPrice > 0)
                {
                    service.Price -= (service.Price * adjustmentValue) / 100; 
                }
            }

            
           bool result =  await _adminRepository.UpdateServiceAsync(service);
            if (!result)
            {
                return false;
            }
            _cache.Remove("ApprovedServices");
            var approvedServices = await _adminRepository.GetApprovedServicesAsync();
            _cache.Set("ApprovedServices", approvedServices, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(10),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            });

            return true;
        }
        public async  Task<AdminDashboardViewModel> GetFilteredUsersAndProvidersAsync(string searchTerm)
        {
            return await _adminRepository.GetFilteredUsersAndProvidersAsync(searchTerm);
        }
        public async Task<bool> ToggleUserBlockStatusAsync(string userId, string reason)
        {
            var user = await _adminRepository.FindUserByIdAsync(userId);
            if (user == null)
            {
                return false;
            }
            user.IsBlocked = !user.IsBlocked;
            bool isSaved = await _adminRepository.UpdateUserStatus(user);
            if (isSaved)
            {
                
                string subject = user.IsBlocked
                    ? "Your ServeEase Account Was Blocked"
                    : "Your ServeEase Account Was Unblocked";

                string message = user.IsBlocked
                    ? $"Dear {user.UserName},\n\nWe regret to inform you that your account has been blocked for the following reason:\n\n{reason}\n\nThank you for your understanding.\n\nRegards,\nServeEase Team"
                    : $"Dear {user.UserName},\n\nWe are pleased to inform you that your account has been unblocked. You can now access all services on ServeEase.\n\nIf you have any questions, please feel free to contact us.\n\nRegards,\nServeEase Team";


                await _notificationService.Notify(user.Id, message);    
                await _emailSender.SendEmailAsync(user.Email, subject, message);
            }
            return isSaved;
        }
        public async Task<bool> ToggleProviderBlockStatusAsync(int providerId, string adminEmail)
        {
            var provider = await _adminRepository.GetProviderWithUserAsync(providerId);
            if (provider == null || provider.User == null)
            {
                return false;
            }
            provider.User.IsBlocked = !provider.User.IsBlocked;
            bool isSaved = await _adminRepository.UpdateProviderStatus(provider);

            if (isSaved)
            {
                string subject = provider.User.IsBlocked
                    ? "Your ServeEase Account Has Been Blocked"
                    : "Your ServeEase Account Has Been Unblocked";

                string status = provider.User.IsBlocked ? "blocked" : "unblocked";
                string message = $@"Dear {provider.User.UserName},We would like to inform you that your ServeEase account has been {status} by the admin for the following reason:
                                Admin Email: {adminEmail}
                                Thank you for your cooperation.
                                Regards,  
                                ServeEase Team";

                await _emailSender.SendEmailAsync(provider.User.Email, subject, message);
            }

            return isSaved;
        }
        public async Task<List<Booking>> GetUserBookingsAsync(string userId)
        {
            return await _adminRepository.UserBookings(userId);
        }

        public async Task<List<Service>> GetProviderBookings(string userId)
        {
            return await _adminRepository.GetProviderBookings(userId);
        }
        public async Task<bool> ToggleServiceStatusAsync(int serviceId, bool isActive, string reason)
        {
            var service = await _adminRepository.GetServiceByIdAsync(serviceId);
            if (service == null)
            {
                return false;
            }

            service.IsActive = isActive;
            _cache.Remove("ApprovedServices");
            await _adminRepository.UpdateServiceAsync(service);
            return true;
        }
        //public async Task<bool> contactAdmin(string name, string email, string message, string userId)
        //{

        //    return true;
        //}

        public async Task<IEnumerable<Booking>> GetRecentBookingsAsync()
        {
            return await _adminRepository.GetRecentBookingsAsync();
        }

        public async Task<int> GetTotalBookingsAsync()
        {
            return await _adminRepository.GetTotalBookingsAsync();
        }

        public async Task<decimal?> GetTotalRevenueAsync()
        {
            return await _adminRepository.GetTotalRevenueAsync();
        }

        public async Task<int> GetTotalUsersAsync()
        {
            return await _adminRepository.GetTotalUsersAsync();
        }
    }
}
