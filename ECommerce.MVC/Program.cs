using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using ECommerce.Infrastructure.Services;
using ECommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ECommerce.MVC
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.
			builder.Services.AddControllersWithViews();

			string connectionstring = new ConfigurationBuilder().AddJsonFile("appsettings.json")
				.Build().GetSection("constr").Value!;
			builder.Services.AddDbContext<AppDbContext>(x=>x.UseSqlServer(connectionstring));

			builder.Services.AddScoped<ICategoryRepo, CategoryService>();
			builder.Services.AddScoped<IProductRepo, ProductService>();
            builder.Services.AddScoped<IImageRepo, ImageService>();
			builder.Services.AddScoped<ICartRepo, CartService>();
            builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>();
			builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<IGuestCartRepo, GuestCartService>();
            builder.Services.AddScoped<IAccountRepo, AccountService>();
            builder.Services.AddScoped<IOrderRepo, OrderService>();
            builder.Services.AddScoped<IWishlistRepo, WishlistService>();
            builder.Services.AddScoped<IReviewRepo, ReviewService>();
            builder.Services.AddScoped<IPaymentRepo, PaymentService>();
            builder.Services.AddScoped<ICouponRepo, CouponService>();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromDays(7);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.Name = ".ECommerce.Session";
            });


            var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Home/Error");
				// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
				app.UseHsts();
			}


            builder.Services.AddSession();

            app.UseHttpsRedirection();
			app.UseStaticFiles();

			app.UseRouting();
			app.UseSession();
			app.UseAuthentication();
			app.UseAuthorization();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                    var logger = services.GetRequiredService<ILogger<DbInitializer>>();
                    await DbInitializer.Initialize(userManager, roleManager, logger);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred during migration/seeding.");
                }
            }

			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Home}/{action=Index}/{id?}");

			app.Run();
		}
	}
}
