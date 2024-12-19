using Microsoft.AspNetCore.Mvc;

namespace ServeEase_v3.Controllers
{
    public class ChatController : Controller
    {
        
        private readonly ChatService _chatService;

        
        public ChatController(ChatService chatService)
        {
            _chatService = chatService;
        }


        public IActionResult Index()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> SendMessage(string receiverId, string message)
        {
            var senderId = User.Identity.Name;
            await _chatService.StoreMessageAsync(senderId, receiverId, message);
            return Ok(new { status = "Message sent" });
        }

        // Get chat history between the current user and a specific receiver
        [HttpGet("history/{receiverId}")]
        public async Task<IActionResult> GetChatHistory(string receiverId)
        {
            var senderId = User.Identity.Name;
            var messages = await _chatService.GetChatHistoryAsync(senderId, receiverId);
            return Ok(messages);
        }
    }
}
