//•  System.Data → Database related functionality 
//•  Humanizer → Data ko human readable banane ke liye (jaise "2 days ago")
using System.Data;
using System.Security.Principal;
using Humanizer;

// Microsoft.AspNetCore.Identity:
 //   Built-in, tested authentication and authorization system with
 //   user/role management, password hashing, tokens and account flows.
using Microsoft.AspNetCore.Identity;

// Entity Framework Core:
//   Object-relational mapper (ORM) to map C# entities to database
//   tables, support migrations, and use LINQ for queries.
using Microsoft.EntityFrameworkCore;

// ASP.NET Core MVC +Razor:
//   Provides server-side rendering with a familiar MVC pattern. Razor
//   tag helpers (asp-for, asp-action) make view binding concise.
using Microsoft.EntityFrameworkCore.Design;

//Identity ke prebuilt Razor / Blazor templates ke liye
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

// NLog logging framework
// Error logs
// Files / console logs
using NLog;
using NLog.Web;
using PowerGridApp.Components;
using PowerGridApp.Dal;
using PowerGridApp.Interfaces;
using PowerGridApp.Repositories;
using PowerGridApp.Services;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PowerGridApp
{
   // Program.cs(Application startup and middleware)
    public class Program
    {
        public async static Task Main(string[] args)
        {
            // Application start hone se pehle hi logging setup
            //    Taki startup errors bhi log ho sake
            //    appsettings.json se config load hoti hai
               var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
            logger.Debug("init main");
            try
            {

                //   Creates the host builder and central configuration container for
                 //   registering services and middleware used by the app.
                       var builder = WebApplication.CreateBuilder(args);

                // Add services to the container.
                //   Registers MVC controllers and Razor view support. This enables
                //   controller-based routes and .cshtml views.
                       builder.Services.AddControllersWithViews();

                
                builder.Services.AddScoped<IAdminRepository, AdminRepository>();
                builder.Services.AddScoped<IConsumerRepository, ConsumerRepository>();

                //   Registers the EF Core DbContext in DI. The call configures the
                //   SQL Server provider and tells EF where migrations are located.
                builder.Services.AddDbContext<PowerGridIdtyDbContext>(options =>
                {
                    string cs = builder.Configuration.GetConnectionString("sqlcs") ?? 
                    throw new InvalidOperationException("cs not found");
                    options.UseSqlServer(cs, b => b.MigrationsAssembly("PowerGridApp.Dal"));
                });

                //   Adds ASP.NET Core Identity to the app: user and role management,
                 //   password hashing, token providers. .AddEntityFrameworkStores ties
                 //   Identity to the application's DbContext so user data is persisted
                 //   in the same database.
                       builder.Services.AddIdentity<Users, IdentityRole>(options =>
                {
                    options.Password.RequiredLength = 8;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireDigit = true;

                    options.User.RequireUniqueEmail = true;

                    options.SignIn.RequireConfirmedEmail = false;
                    options.SignIn.RequireConfirmedPhoneNumber = false;
                    options.SignIn.RequireConfirmedAccount = false;
                }).AddEntityFrameworkStores<PowerGridIdtyDbContext>()
                  .AddDefaultTokenProviders();

                // NLog: Setup NLog for Dependency injection
                //   Replaces default logging providers and configures NLog for DI so
                //   the application uses NLog for structured logging and file output.
                       builder.Logging.ClearProviders();
                //➡️ NLog ko primary logger bana rahe ho
                builder.Host.UseNLog();


                //   Finalizes the application build and returns the configured WebApp
                //   which we run.
                       var app = builder.Build();


                // Calls a startup seeding routine to ensure roles, an admin user,
               //   and sample domain data exist. Useful for demos and initial setup.
                await SeedService.SeedDatabase(app.Services);

                // Configure the HTTP request pipeline.
                if (!app.Environment.IsDevelopment())
                {
                    app.UseExceptionHandler("/Home/Error");
                }

                //   Enables serving files from wwwroot (css, js, images).
                app.UseStaticFiles();

                //   Adds routing middleware which matches request URLs to controller
                 //   endpoints.
                       app.UseRouting();

                // Enable authentication before authorization

                //   Adds authentication middleware that sets HttpContext.User based on
                //   the incoming cookie or token  required before authorization.
                app.UseAuthentication();

                //   Adds authorization middleware that enforces [Authorize] and
               //   role-based policies for endpoints.
                app.UseAuthorization();

                app.UseStatusCodePagesWithReExecute("/Home/HandleError/{0}");

                //   Sets up the default controller route: {controller=Home}/{action=Index}/{id?}.
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                app.Run();

            }

            //if Try fails catch will run with the exception details in the variable "exception"
            //with the error message and stack trace, which can be logged or handled as needed.
            catch (Exception exception)
            {
                // NLog: catch setup errors
                logger.Error(exception, "Stopped program because of exception");

                //throwing the exception again after logging it allows the application to terminate gracefully
                //and ensures that the error is not silently ignored, which can be crucial for debugging
                //and maintaining the integrity of the application.
                throw;
            }
            finally
            {
                // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
                NLog.LogManager.Shutdown();
            }
        }
    }
}
