using System;
using System.IO;
using System.Linq;
using System.Security.Principal;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PowerGridApp.Components;
using PowerGridApp.Dal;

namespace PowerGridApp.Services
{
    public class SeedService
    {
        public static async Task SeedDatabase(IServiceProvider serviceProvider)
        {
            //Scoped services(DbContext, Identity) safely use karne ke liye
            using var scope = serviceProvider.CreateScope();
            //Get Required Services
            var context = scope.ServiceProvider.GetRequiredService<PowerGridIdtyDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Users>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedService>>();

            try
            {
                // Ensure the database schema is provisioned
                logger.LogInformation("Ensuring the database is created and migrated.");
                //Agar database / tables nahi hain:Automatically create ho jayengi
                await context.Database.EnsureCreatedAsync();

                // Initialize Operational Roles
                logger.LogInformation("Seeding grid operational roles.");
                await AddRoleAsync(roleManager, "Admin");
                await AddRoleAsync(roleManager, "Customer");
                await AddRoleAsync(roleManager, "MeterReader");
                await AddRoleAsync(roleManager, "BillingOfficer");
                await AddRoleAsync(roleManager, "ServiceEngineer");

                // Initialize Primary Administrative Account
                logger.LogInformation("Seeding master administrative user.");
                var adminEmail = "admin@powerapp.com";
                //Agar admin user pehle se nahi hai to naya banao
                if (await userManager.FindByEmailAsync(adminEmail) == null)
                {
                    var adminUser = new Users
                    {
                        FullName = "Omkar Khodade",
                        UserName = adminEmail,
                        NormalizedUserName = adminEmail.ToUpper(),
                        Email = adminEmail,
                        NormalizedEmail = adminEmail.ToUpper(),
                        EmailConfirmed = true,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        IsActive = true
                    };

                    var result = await userManager.CreateAsync(adminUser, "Admin@1234");
                    if (result.Succeeded)
                    {
                        logger.LogInformation("Assigning Admin role to the master user.");
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                    }
                    else
                    {
                        logger.LogError("Critical Failure: Unable to create admin user: {Errors}",
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }

                // Agar Consumer table empty hai tabhi seed karo
                if (!context.Consumers.Any())
                {
                    logger.LogInformation("Seeding initial grid telemetry: Consumers, Meters, and Invoices.");

                    var consumer = new Consumer
                    {
                        Name = "John Doe",
                        HouseNo = "12B",
                        AddressLine1 = "123 Main Street",
                        AddressLine2 = "Apartment 4",
                        District = "Central District",
                        State = "Tamil Nadu",
                        Country = "India",
                        PostalCode = "600001",
                        Landmark = "Near City Park",
                        PhoneNo = "555-0100",
                        EmailAddress = "john.doe@example.com"
                    };

                    context.Consumers.Add(consumer);
                    await context.SaveChangesAsync();

                    var meter = new Meter
                    {
                        ConsumerId = consumer.ConsumerId,
                        MeterNumber = "MTR-1001",
                        InstallationDate = DateTime.UtcNow.AddYears(-1)
                    };
                    context.Meters.Add(meter);
                    await context.SaveChangesAsync();

                    var reading = new MeterReading
                    {
                        MeterId = meter.MeterId,
                        ReadingDate = DateTime.UtcNow.Date,
                        UnitsConsumed = 123.45m
                    };
                    context.MeterReadings.Add(reading);

                    var bill = new Bill
                    {
                        ConsumerId = consumer.ConsumerId,
                        BillingDate = DateTime.UtcNow.Date,
                        UnitsConsumed = reading.UnitsConsumed,
                        TotalAmount = Math.Round(reading.UnitsConsumed * 0.15m, 2),
                        PaymentStatus = PaymentStatus.PENDING
                    };
                    context.Bills.Add(bill);

                    var outage = new Outage
                    {
                        ConsumerId = consumer.ConsumerId,
                        //Current date se 7 din peeche
                        OutageDate = DateTime.UtcNow.AddDays(-7),
                        //Current date se 6 din peeche
                        RestorationDate = DateTime.UtcNow.AddDays(-6),
                        Status = OutageStatus.RESTORED
                    };
                    context.Outages.Add(outage);

                    var report = new ComplianceReport
                    {
                        ReportDate = DateTime.UtcNow.Date,
                        TotalUnitsConsumed = reading.UnitsConsumed,
                        RevenueGenerated = bill.TotalAmount,
                        Remarks = "Initial grid seed data - Automated Entry"
                    };
                    context.ComplianceReports.Add(report);

                    await context.SaveChangesAsync();
                    logger.LogInformation("Database seeding successfully completed.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "A critical exception occurred during database initialization.");
            }
        }

        private static async Task AddRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!result.Succeeded)
                {
                    throw new Exception($"System Error: Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
}