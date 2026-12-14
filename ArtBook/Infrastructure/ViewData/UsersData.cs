using ArtBook.Models;

namespace ArtBook.Infrastructure.ViewData
{
    public class UsersData
    {
        public string PageHeader { get; set; }
        public List<ProfileData> Users { get; set; }
    }
}
