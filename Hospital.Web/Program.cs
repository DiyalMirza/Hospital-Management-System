using Hospital.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Hospital.Utilities;
using Hospital.Repositories.Interfaces;
using Hospital.Repositories.Implementations;
using Microsoft.AspNetCore.Identity.UI.Services;
using Hospital.Models;
using Hospital.Services;

namespace Hospital.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {

            // BUILDER Object
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

            //Problem to be resolved

            builder.Services.AddScoped<IDbintializer, DbInitializer>();
            builder.Services.AddTransient<IUnitofWork, UnitOfWork>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            builder.Services.AddTransient<IHospitalInfo, HospitalInfoService>();
            builder.Services.AddTransient<IRoomService, RoomService>();
            builder.Services.AddTransient<IContactService, ContactService>();

            builder.Services.AddRazorPages();

            // Add services to the container/Session
            builder.Services.AddControllersWithViews();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(0.03);  // Set the session timeout
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true; // Make the session cookie essential
            });

            







            // APP Object
            var app = builder.Build();

            
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            DataSedding();

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseSession(); // Add session middleware here, before app.UseRouting()
            app.UseRouting();
            app.UseAuthentication();;
            app.UseAuthorization();
            app.MapRazorPages();
            app.MapControllerRoute(
                name: "default",
                pattern: "{Area=admin}/{controller=Hospitals}/{action=Index}/{id?}");

            

            app.Run();

            


            void DataSedding()
            {
                using (var scope = app.Services.CreateScope())
                {
                    var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbintializer>();
                    dbInitializer.Initialize(); // or Seed(), depending on your method name
                }
            }

        }
    }
}