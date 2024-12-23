//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore.Metadata.Internal;

//namespace ServeEase_v3.Controllers
//{
//    //public class ChatController : Controller
//    //{

//    //    private readonly ChatService _chatService;


//    //    public ChatController(ChatService chatService)
//    //    {
//    //        _chatService = chatService;
//    //    }


//    //    public IActionResult Index()
//    //    {
//    //        return View();
//    //    }



//    //    [HttpPost]
//    //    public async Task<IActionResult> SendMessage(string receiverId, string message)
//    //    {
//    //        var senderId = User.Identity.Name;
//    //        await _chatService.StoreMessageAsync(senderId, receiverId, message);
//    //        return Ok(new { status = "Message sent" });
//    //    }

//    //    [HttpGet("history/{receiverId}")]
//    //    public async Task<IActionResult> GetChatHistory(string receiverId)
//    //    {
//    //        var senderId = User.Identity.Name;
//    //        var messages = await _chatService.GetChatHistoryAsync(senderId, receiverId);
//    //        return Ok(messages);
//    //    }
//    //}



//    [Route("api/chat")]
//    public class ChatController : ControllerBase
//    {
//        private readonly ChatService _chatService;

//        public ChatController(ChatService chatService)
//        {
//            _chatService = chatService;
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }

//        [HttpPost("send")]
//        public async Task<IActionResult> SendMessage(string receiverId, string message)
//        {
//            var senderId = User.Identity.Name;
//            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
//                return BadRequest("Invalid sender or receiver.");

//            await _chatService.StoreMessageAsync(senderId, receiverId, message);
//            return Ok(new { status = "Message sent" });
//        }

//        [HttpGet("history/{receiverId}")]
//        public async Task<IActionResult> GetChatHistory(string receiverId)
//        {
//            var senderId = User.Identity.Name;
//            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
//                return BadRequest("Invalid sender or receiver.");

//            var messages = await _chatService.GetChatHistoryAsync(senderId, receiverId);
//            return Ok(messages);
//        }
//    }


//}




using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ServeEase_v3.Controllers
{
    public class ChatController : Controller
    {
        private readonly ChatService _chatService;
        private readonly UserManager<User> _userManager;
        private readonly UserProfileService _profileService;
        public ChatController(ChatService chatService,UserManager<User> userManager,UserProfileService userProfileService)
        {
            _chatService = chatService;
            _userManager = userManager;
            _profileService = userProfileService;
        }

        // Render the chat view
        public async  Task<IActionResult> ChatRoom(string receiverId)
        {
            User user = await _userManager.GetUserAsync(User);
            User reciever = await _profileService.GetUserByIdAsync(receiverId);
            string senderId = user.Id;
            List<Chat> chatHistory = _chatService.GetChatMessages(senderId, receiverId);
            ViewBag.CurrentUserId = user.Id;
            ViewBag.ReceiverId = receiverId;
            ViewBag.Sendername = user.UserName;
            ViewBag.ReceiverName=reciever.UserName;
            ViewBag.Userrole = User.IsInRole("Admin")?"Admin" : User.IsInRole("User")?"User":"Provider";
            return View("Index",chatHistory);
        }

        // Send a message
        [HttpPost]
        public async Task<IActionResult> SendMessage(string receiverId, string message)
        {
            var user = await _userManager.GetUserAsync(User);
            var senderId = user.Id;
            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
            {
                TempData["Error"] = "Invalid sender or receiver.";
                return RedirectToAction("ChatRoom", new { receiverId });
            }

            await _chatService.StoreMessageAsync(senderId, receiverId, message);
            return RedirectToAction("ChatRoom", new { receiverId });
        }

        public async Task<IActionResult> GetChatHistory(string receiverId)
        {
            User user = await _userManager.GetUserAsync(User);
            string senderId = user.Id;
            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                return BadRequest("Invalid sender or receiver.");

            var messages = await _chatService.GetChatHistoryAsync(senderId, receiverId);
            return PartialView("_ChatHistory", messages); 
        }
    }
}

