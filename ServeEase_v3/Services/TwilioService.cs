using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using System.Threading.Tasks;
using Twilio.Exceptions;
namespace ServeEase_v3.Services
{
    public class TwilioService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _fromPhoneNumber;

        public TwilioService(IConfiguration configuration)
        {
            _accountSid = configuration["Twilio:AccountSid"];
            _authToken = configuration["Twilio:AuthToken"];
            _fromPhoneNumber = configuration["Twilio:FromPhoneNumber"];
        }

        public async Task MakeCallAsync(string toPhoneNumber, string message)
        {
            TwilioClient.Init(_accountSid, _authToken);

            var call = await CallResource.CreateAsync(
                to: new PhoneNumber(toPhoneNumber),
                from: new PhoneNumber(_fromPhoneNumber),
                url: new Uri($"http://twimlets.com/message?Message%5B0%5D={Uri.EscapeDataString(message)}")
            );
        }
        public async Task<bool> SendSmsAsync(string toPhoneNumber, string message)
        {
            try
            {
                if (!toPhoneNumber.StartsWith("+"))
                {
                    toPhoneNumber = "+91" + toPhoneNumber;
                }

                var messageResource = await MessageResource.CreateAsync(
                    body: message,
                    from: new PhoneNumber(_fromPhoneNumber),
                    to: new PhoneNumber(toPhoneNumber)
                );

                if (messageResource.ErrorCode != null)
                {
                    Console.WriteLine($"Error sending SMS: {messageResource.ErrorMessage}");
                    return false;
                }

                Console.WriteLine($"Message sent successfully to {toPhoneNumber}");
                return true;
            }
            catch (ApiException ex)
            {
                
                Console.WriteLine($"Twilio API Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }
    }
}
