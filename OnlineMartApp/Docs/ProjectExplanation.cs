// This file contains line-by-line explanations and high-level notes for the
// Smart Power Grid Monitoring & Billing System project. It is intended for
// provided in the project's documentation and source files.
//
// Keep this file as read-only documentation inside the repository. It does
// not affect application behavior.
//
// NOTE: Explanations are grouped by responsibility (Startup, Identity,
// DbContext, Seed, Account flows, Admin flows, Controllers & Views). Each
// commented line explains why a construct is used and what it does.

namespace PowerGridApp.Docs
{
    public static class ProjectExplanation
    {
        /*
         * Program.cs (Application startup and middleware)
         * ------------------------------------------------
         * // var logger = NLog.LogManager.Setup()... :
         * //   Initializes NLog early so startup errors can be logged before the
         * //   host is built. Useful for diagnosing configuration failures.
         *
         * // var builder = WebApplication.CreateBuilder(args);
         * //   Creates the host builder and central configuration container for
         * //   registering services and middleware used by the app.
         *
         * // builder.Services.AddControllersWithViews();
         * //   Registers MVC controllers and Razor view support. This enables
         * //   controller-based routes and .cshtml views.
         *
         * // builder.Services.AddDbContext<PowerGridIdtyDbContext>(...):
         * //   Registers the EF Core DbContext in DI. The call configures the
         * //   SQL Server provider and tells EF where migrations are located.
         *
         * // builder.Services.AddIdentity<Users, IdentityRole>(...)
         * //   Adds ASP.NET Core Identity to the app: user and role management,
         * //   password hashing, token providers. .AddEntityFrameworkStores ties
         * //   Identity to the application's DbContext so user data is persisted
         * //   in the same database.
         *
         * // builder.Logging.ClearProviders(); builder.Host.UseNLog();
         * //   Replaces default logging providers and configures NLog for DI so
         * //   the application uses NLog for structured logging and file output.
         *
         * // var app = builder.Build();
         * //   Finalizes the application build and returns the configured WebApp
         * //   which we run.
         *
         * // await SeedService.SeedDatabase(app.Services);
         * //   Calls a startup seeding routine to ensure roles, an admin user,
         * //   and sample domain data exist. Useful for demos and initial setup.
         *
         * // app.UseStaticFiles();
         * //   Enables serving files from wwwroot (css, js, images).
         *
         * // app.UseRouting();
         * //   Adds routing middleware which matches request URLs to controller
         * //   endpoints.
         *
         * // app.UseAuthentication();
         * //   Adds authentication middleware that sets HttpContext.User based on
         * //   the incoming cookie or token  required before authorization.
         *
         * // app.UseAuthorization();
         * //   Adds authorization middleware that enforces [Authorize] and
         * * //   role-based policies for endpoints.
         *
         * // app.MapControllerRoute(...)
         * //   Sets up the default controller route: {controller=Home}/{action=Index}/{id?}.
         */

        /*
         * Why these libraries and frameworks are used
         * ------------------------------------------
         * // ASP.NET Core MVC + Razor:
         * //   Provides server-side rendering with a familiar MVC pattern. Razor
         * //   tag helpers (asp-for, asp-action) make view binding concise.
         *
         * // Entity Framework Core:
         * //   Object-relational mapper (ORM) to map C# entities to database
         * //   tables, support migrations, and use LINQ for queries.
         *
         * // Microsoft.AspNetCore.Identity:
         * //   Built-in, tested authentication and authorization system with
         * //   user/role management, password hashing, tokens and account flows.
         *
         * // NLog: logging provider for structured logs.
         */

        /*
         * PowerGridIdtyDbContext (Data access & Identity integration)
         * ------------------------------------------------------------
         * // Inherit IdentityDbContext<Users> to include ASP.NET Identity tables
         * // (AspNetUsers, AspNetRoles, etc.) and your domain DbSets in the same
         * // context so you can relate domain entities to users if needed.
         *
         * // Expose DbSet<Consumer>, DbSet<Meter>, DbSet<MeterReading>, DbSet<Bill>,
         * // DbSet<Outage>, DbSet<ComplianceReport> so EF tracks these entities
         * // and generates migration code for them.
         */

        /*
         * Users model
         * -----------
         * // Inherit IdentityUser and extend with 'FullName' and 'IsActive'.
         * // FullName is a display property. IsActive is enforced at login to
         * // allow administrators to enable/disable accounts without deletion.
         */

        /*
         * SeedService.SeedDatabase
         * -------------------------
         * // Purpose: ensure the DB exists, create roles (Admin, Customer),
         * // and create a demo admin user with a known password. Also seeds
         * // sample domain data for demos (consumer, meter, reading, bill,
         * // outage, compliance report) when the DB is empty.
         *
         * // Why we call it at startup: makes first-run demos simple  you
         * // can log in as admin immediately and see data.
         */

        /*
         * AccountController - Login and Register workflows (core explanation)
         * ------------------------------------------------------------------
         * // Register (POST):
         * //  - Model binding fills RegisterViewModel from the form.
         * //  - Create a Users object with provided email and name, set
         * //    IsActive=false by default for admin activation or verification.
         * //  - Call userManager.CreateAsync(user, password) to create user
         * //    and safely store a password hash.
         * //  - Ensure 'Customer' role exists and add the user to it.
         * //  - SignInManager.SignInAsync optionally signs in the registered user.
         *
         * // Login (POST):
         * //  - Use SignInManager.PasswordSignInAsync(email, password, ...) to
         * //    validate credentials and issue an authentication cookie.
         * //  - Fetch the user from UserManager to check custom flags (IsActive)
         * //    and role membership using userManager.IsInRoleAsync.
         * //  - Redirect the user depending on role: Admin -> Admin area,
         * //    Customer -> Customer home.
         * //  - If user is inactive or role not assigned, return error or
         * //    fallback route.
         *
         * // Why use SignInManager and UserManager:
         * //  - SignInManager handles credential checks and cookie creation.
         * //  - UserManager provides operations on the user store (roles, flags).
         */

        /*
         * Admin workflows and controllers
         * --------------------------------
         * // AdminController.Index:
         * //  - Authorized only to Admin (Authorize attribute).
         * //  - Uses DbContext to compute counts for dashboard metrics and
         * //    returns a small ViewModel that the Admin view renders as cards.
         *
         * // UserManagerController.ToggleStatus:
         * //  - Allows Admin to flip a user's IsActive flag. This shows how
         * //    you can manage custom user properties stored in the Identity
         * //    user table.
         *
         * // ConsumerController, MeterController, ReadingController,
         * // BillingController, OutageController, ReportController:
         * //  - Standard MVC CRUD controllers: Index, Details, Create (GET/POST),
         * //    Edit (GET/POST), Delete (GET/POST).
         * //  - Each uses EF Core to query and persist domain entities.
         */

        /*
         * Views and Tag Helpers
         * ---------------------
         * // Razor views use tag helpers like 'asp-for' to bind inputs to model
         * // properties, and 'asp-action'/'asp-controller' to build links.
         * // 'asp-validation-for' plus the _ValidationScriptsPartial enables
         * // unobtrusive client-side validation (jquery validate).
         *
         * // Layout files (_Layout.cshtml, _AdminLayout.cshtml, _CustomerLayout.cshtml)
         * // centralize the navbar and render body content  they use injected
         * // UserManager/SignInManager to conditionally display admin/customer
         * // menu items based on the authenticated user's roles.
         */

        /*
         * EF Core Migrations (how and why)
         * --------------------------------
         * // Migrations snapshot code was kept in PowerGridApp.Dal/Migrations.
         * // Common commands used during development:
         * //  - dotnet ef migrations add <Name> -p PowerGridApp.Dal -s OnlineMartApp --context PowerGridIdtyDbContext
         * //    (Scaffolds the C# migration code in the Dal project.)
         * //  - dotnet ef database update -p PowerGridApp.Dal -s OnlineMartApp --context PowerGridIdtyDbContext
         * //    (Applies pending migrations to the database.)
         *
         * // Note: destructive changes (column drops) permanently remove data
         * // unless you explicitly migrate values first. Always backup important
         * // databases before applying migrations in production.
         */

        /*
         * Typical request life-cycle (example: Create Consumer)
         * -----------------------------------------------------
         * // 1) Browser requests GET /Consumer/Create -> Controller returns view
         * //    with an empty Consumer model.
         * // 2) User fills form and submits POST /Consumer/Create. Model binding
         * //    creates a Consumer instance from posted form fields.
         * // 3) Controller POST action checks ModelState.IsValid, adds the
         * //    Consumer to the DbContext and calls SaveChangesAsync(). EF
         * //    generates an INSERT statement and persists the data.
         * // 4) Controller redirects to Index, and the new record appears in the list.
         */

        /*
         * Quick demo checklist to verify everything works locally
         * -------------------------------------------------------
         * // 1) Confirm connection string in OnlineMartApp/appsettings.json.
         * // 2) Build and run the app (dotnet run or VS Debug).
         * // 3) Login as seeded admin (admin@hrapp.com / Admin@1234) and
         * //    demonstrate the Admin menu and CRUD pages.
         * // 4) Create Consumer -> Meter -> Reading -> Bill -> mark Paid -> Report.
         */

    }
}
