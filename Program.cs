using FilmTicketApp.Data;
using FilmTicketApp.Data.Services;
using FilmTicketApp.Hubs;
using Microsoft.EntityFrameworkCore;

namespace FilmTicketApp
{
   public class Program
   {
      public static void Main(string[] args)
      {
         var builder = WebApplication.CreateBuilder(args);

         // Add services to the container.
         builder.Services.AddControllersWithViews();
         builder.Services.AddDbContext<AppDBContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnectionString")));

         // Add session services for authentication
         builder.Services.AddSession(options =>
         {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
         });

         // Add authentication and authorization services
         builder.Services.AddAuthentication("Cookies")
             .AddCookie("Cookies", options =>
             {
                 options.LoginPath = "/Account/Login";
                 options.LogoutPath = "/Account/Logout";
                 options.AccessDeniedPath = "/Account/Forbidden";
             });
         builder.Services.AddAuthorization();

         // Remove ConfigureApplicationCookie as we're not using Identity

         builder.Services.AddScoped<ISeatManagementService, SeatManagementService>();
         builder.Services.AddScoped<IPriceNotificationService, PriceNotificationService>();
         builder.Services.AddScoped<IMovieService, MovieService>();
         builder.Services.AddScoped<ICinemaService, CinemaService>();
         builder.Services.AddScoped<ISessionService, SessionService>();
         
         // Add SignalR services
         builder.Services.AddSignalR();
         


         var app = builder.Build();

         // Configure the HTTP request pipeline.
         if (!app.Environment.IsDevelopment())
         {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
         }


         app.UseHttpsRedirection();
         app.UseStaticFiles();

         app.UseRouting();
         app.UseAuthentication();
         app.UseSession();
         app.UseAuthorization();

         app.MapControllerRoute(
             name: "default",
             pattern: "{controller=Home}/{action=Index}/{id?}");
             
         // Map SignalR hub
         app.MapHub<FilmTicketApp.Hubs.PriceUpdateHub>("/priceUpdateHub");
             
         // Seed the database
         AppDBInitializer.Seed(app);

         app.Run();

         
      }
   }
}
