using ECommerce.Core.Enums;
using ECommerce.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.MVC.Controllers
{
    public class RemoteController : Controller
    {
        public AppDbContext _context { get; }
        public RemoteController(AppDbContext context) 
        {
            _context = context;
        }

        public ActionResult checkAge(int Age)
        {
            if (Age > 0) { return Json(true); } else { return Json(false); }
        }
        public ActionResult CheckChars(string FullName)
        {
            bool isChars = FullName.All(c => char.IsLetter(c) || c == ' ');
            return Json(isChars);
        }
        public ActionResult checkValid2(string Phone)
        {
            if (_context.Users.Any(x => x.PhoneNumber == Phone)) { return Json("Already Existed Phone Number !!!!"); }
            if (Phone.Length != 11) return Json(false);
            bool isNumeric = Phone.All(char.IsDigit);
            return Json(isNumeric);
        }
        public ActionResult CheckNoGender(Gender Gender)
        {
            if (Gender == Gender.Female || Gender == Gender.Male)
                return Json(true);
            return Json(false);
        }
        public ActionResult IsUnique(string UserName)
        {
            var user = _context.Users.FirstOrDefault(x => x.UserName == UserName);
            if (user == null)
            {
                return Json(true);
            }
            return Json(true);
        }

    }
}
