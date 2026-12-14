using ArtBook.Models;

namespace ArtBook.Infrastructure.ViewData
{
    public class ChatMessageData
    {
        public bool FromMe { get; set; }
        public ChatMessage Message { get; set; }
    }
}
