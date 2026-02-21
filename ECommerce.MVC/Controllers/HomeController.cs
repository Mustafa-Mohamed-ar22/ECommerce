using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Services;
using ECommerce.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace ECommerce.MVC.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
        private readonly ICategoryRepo categoryService;

        public HomeController(ILogger<HomeController> logger, ICategoryRepo categoryService)
        {
            _logger = logger;
            this.categoryService = categoryService;
        }
        public async Task<IActionResult> IndexAsync()
		{
            ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name");
            return View();
		}

		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
