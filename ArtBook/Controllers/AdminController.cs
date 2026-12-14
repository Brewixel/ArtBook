using Microsoft.AspNetCore.Mvc;
using ArtBook.Models;
using ArtBook.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using System.Data;

namespace ArtBook.Controllers
{
    [Authorize(Roles = Constants.RoleNames.Admin)]
    public class AdminController : Controller
    {
        public IActionResult Admin()
        {
            return View();
        }
    }
}
