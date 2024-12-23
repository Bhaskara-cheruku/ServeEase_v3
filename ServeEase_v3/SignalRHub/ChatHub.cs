
namespace ServeEase_v3.SignalRHub
{
    //public class ChatHub: Hub
    //{
    //    private readonly ChatService _chatService;

    //    public ChatHub(ChatService chatService)
    //    {
    //        _chatService = chatService;
    //    }

    //    public async Task SendMessage(string receiverId, string message)
    //    {
    //        var senderId = Context.UserIdentifier;

    //        await _chatService.StoreMessageAsync(senderId, receiverId, message);

    //        await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, message);
    //    }
    //}
    public class ChatHub : Hub
    {
        private readonly ChatService _chatService;

        public ChatHub(ChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task SendMessage(string receiverId, string message)
        {
            var senderId = Context.UserIdentifier;
            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                throw new HubException("Invalid sender or receiver.");

            await _chatService.StoreMessageAsync(senderId, receiverId, message);
            await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, message);
        }

        public async Task MarkAsRead(string receiverId, string senderId)
        {
            await _chatService.MarkMessagesAsReadAsync(receiverId, senderId);
        }
    }

}
