
namespace ServeEase_v3.SignalRHub
{
    public class ChatHub: Hub
    {
        private readonly ChatService _chatService;

        public ChatHub(ChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task SendMessage(string receiverId, string message)
        {
            var senderId = Context.UserIdentifier;

            // Store message in the database
            await _chatService.StoreMessageAsync(senderId, receiverId, message);

            // Send the message to the receiver
            await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, message);
        }
    }
}
