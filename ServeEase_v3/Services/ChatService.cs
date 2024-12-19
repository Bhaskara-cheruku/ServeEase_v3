namespace ServeEase_v3.Services
{
    public class ChatService
    {
        private readonly ApplicationDbContext _context;

        public ChatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task StoreMessageAsync(string senderId, string receiverId, string message)
        {
            var chatMessage = new Chat
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Message = message
            };

            _context.Chats.Add(chatMessage);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Chat>> GetChatHistoryAsync(string userId1, string userId2)
        {
            return await _context.Chats
                .Where(m => (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                            (m.SenderId == userId2 && m.ReceiverId == userId1))
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
        }
    }
}
