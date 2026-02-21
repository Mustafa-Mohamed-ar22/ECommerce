using ECommerce.Core.Entities;
using ECommerce.Core.Enums;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace ECommerce.MVC.Controllers
{
	public class AccountController : Controller
	{
		private AppDbContext _context;
		private readonly SignInManager<ApplicationUser> signInManager;
		public UserManager<ApplicationUser> UserManager { get; }
		public RoleManager<IdentityRole> roleManager { get; }
        private readonly IAccountRepo _accountService;
        public AccountController(AppDbContext _context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager, IAccountRepo accountService)
		{
			this._context = _context;
			UserManager = userManager;
			this.roleManager = roleManager;
			this.signInManager = signInManager;
            _accountService = accountService;
        }
		[AllowAnonymous]
		[HttpGet]
		public IActionResult Login()
		{
			return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginViewmodel)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = await UserManager.FindByNameAsync(loginViewmodel.Username);
                List<Claim> claims = new List<Claim>();

                if (user != null && !user.isActive)
                {
                    ModelState.AddModelError("", "Your account has been deactivated. Please contact an administrator.");
                    return View(loginViewmodel);
                }

                if (user is not null)
                {
                    bool isCorrect = await UserManager.CheckPasswordAsync(user, loginViewmodel.Password);
                    if (isCorrect)
                    {
                        user.isActive = true;
                        user.LastLogin = DateTime.Now;
                        await _context.SaveChangesAsync();

                        claims.Add(new Claim("Id", user.Id));
                        claims.Add(new Claim("Name", user.FullName));
                        claims.Add(new Claim("Username", user.UserName));
                        claims.Add(new Claim("IsActive", user.isActive.ToString()));

                        await signInManager.SignInWithClaimsAsync(user, loginViewmodel.rememberMe, claims);

                        // merge
                        try
                        {
                            await _accountService.MergeGuestCartOnLoginAsync(user.Id);
                        }
                        catch (Exception ex)
                        {
                            // don't block the login 
                        }

                        return RedirectToAction("Index", "Home");
                    }
                }
                ModelState.AddModelError("", "UserName or Password is incorrect");
            }

            ModelState.AddModelError("", "UserName or Password is incorrect");
            return View(loginViewmodel);
        }
        [HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Logout()
		{
			await signInManager.SignOutAsync();

			Response.Cookies.Delete(".AspNetCore.Identity.Application");
			Response.Cookies.Delete(".AspNetCore.Antiforgery");

			foreach (var cookie in Request.Cookies.Keys)
			{
				if (cookie.StartsWith(".AspNetCore"))
				{
					Response.Cookies.Delete(cookie);
				}
			}
			return RedirectToAction("Login", "Account");
		}

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel
            {
                Gender = Gender.NotSelected,
                GenderList = new List<SelectListItem>
                 {
                     new SelectListItem { Value = "0", Text = "Select Gender", Selected = true },
                     new SelectListItem { Value = "1", Text = "Female" },
                     new SelectListItem { Value = "2", Text = "Male" },
                 }
            });
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser()
                {
                    FullName = viewModel.FullName,
                    UserName = viewModel.UserName,
                    PhoneNumber = viewModel.Phone,
                    CreatedAt = DateTime.Now,
                    isActive = true,
                    Email = viewModel.Email,
                    FullAddress = viewModel.Email
                };

                var result = await UserManager.CreateAsync(user, viewModel.Password);

                if (result.Succeeded)
                {
                    var resultRole = await UserManager.AddToRoleAsync(user, "Customer");
                    await _context.SaveChangesAsync();

                    if (resultRole.Succeeded)
                    {
                        // auto login and merge
                        await signInManager.SignInAsync(user, isPersistent: false);

                        try
                        {
                            await _accountService.MergeGuestCartOnLoginAsync(user.Id);
                        }
                        catch (Exception ex)
                        {
                            // دونت بلوك ذا لوجين
                        }
                        TempData["Success"] = "Account created successfully! Welcome to our store.";
                        return RedirectToAction("Index", "Home");
                    }
                }

                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View(viewModel);
        }

    }
}
