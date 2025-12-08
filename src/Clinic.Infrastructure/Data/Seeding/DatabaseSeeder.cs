using Clinic.Domain.Constants;
using Clinic.Domain.Entities;
using Clinic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Clinic.Infrastructure.Data.Seeding
{
    /// <summary>
    /// Database seeder to populate initial data
    /// Creates default roles and test users
    /// </summary>
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            try
            {
                // Ensure database is created
                await context.Database.MigrateAsync();

                // Seed roles
                try
                {
                    await SeedRolesAsync(context, logger);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Failed to seed roles - they may already exist");
                }

                // Seed default users
                try
                {
                    await SeedUsersAsync(context, logger);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Failed to seed users - they may already exist");
                }

                // Seed sample patients
                try
                {
                    await SeedPatientsAsync(context, logger);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Failed to seed patients - they may already exist");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database");
                throw;
            }
        }

        private static async Task SeedRolesAsync(ClinicDbContext context, ILogger logger)
        {
            if (await context.Roles.AnyAsync())
            {
                logger.LogInformation("Roles already exist, skipping seed");
                return;
            }

            var roles = new[]
            {
                new Role { Id = Guid.NewGuid(), Name = Roles.SuperUser, Description = "Full system access" },
                new Role { Id = Guid.NewGuid(), Name = Roles.Doctor, Description = "Can view patients and add clinical notes" },
                new Role { Id = Guid.NewGuid(), Name = Roles.Nurse, Description = "Can manage patients and appointments" },
                new Role { Id = Guid.NewGuid(), Name = Roles.Cashier, Description = "Can manage billing and payments" },
                new Role { Id = Guid.NewGuid(), Name = Roles.Patient, Description = "Patient role with limited access" }
            };

            context.Roles.AddRange(roles);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} roles", roles.Length);
        }

        private static async Task SeedUsersAsync(ClinicDbContext context, ILogger logger)
        {
            if (await context.Users.AnyAsync())
            {
                logger.LogInformation("Users already exist, skipping seed");
                return;
            }

            // Get roles
            var superUserRole = await context.Roles.FirstAsync(r => r.Name == Roles.SuperUser);
            var doctorRole = await context.Roles.FirstAsync(r => r.Name == Roles.Doctor);
            var nurseRole = await context.Roles.FirstAsync(r => r.Name == Roles.Nurse);
            var cashierRole = await context.Roles.FirstAsync(r => r.Name == Roles.Cashier);

            // Password is "Admin@123" for all test users (hashed with BCrypt)
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");

            var users = new[]
            {
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "admin",
                    Email = "admin@clinic.com",
                    PasswordHash = passwordHash,
                    FirstName = "System",
                    LastName = "Administrator",
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "dr.smith",
                    Email = "dr.smith@clinic.com",
                    PasswordHash = passwordHash,
                    FirstName = "John",
                    LastName = "Smith",
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "dr.jones",
                    Email = "dr.jones@clinic.com",
                    PasswordHash = passwordHash,
                    FirstName = "Sarah",
                    LastName = "Jones",
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "nurse.mary",
                    Email = "nurse.mary@clinic.com",
                    PasswordHash = passwordHash,
                    FirstName = "Mary",
                    LastName = "Johnson",
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    Username = "cashier.bob",
                    Email = "cashier.bob@clinic.com",
                    PasswordHash = passwordHash,
                    FirstName = "Bob",
                    LastName = "Williams",
                    IsActive = true
                }
            };

            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            // Assign roles
            var userRoles = new[]
            {
                new UserRole { UserId = users[0].Id, RoleId = superUserRole.Id },
                new UserRole { UserId = users[1].Id, RoleId = doctorRole.Id },
                new UserRole { UserId = users[2].Id, RoleId = doctorRole.Id },
                new UserRole { UserId = users[3].Id, RoleId = nurseRole.Id },
                new UserRole { UserId = users[4].Id, RoleId = cashierRole.Id }
            };

            context.UserRoles.AddRange(userRoles);
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {Count} users with roles", users.Length);
        }

        private static async Task SeedPatientsAsync(ClinicDbContext context, ILogger logger)
        {
            if (await context.Patients.AnyAsync())
            {
                logger.LogInformation("Patients already exist, skipping seed");
                return;
            }

            var patients = new[]
            {
                new Patient
                {
                    Id = Guid.NewGuid(),
                    NationalId = "1234567890",
                    PhoneNumber = "+1-555-0100",
                    FirstName = "Alice",
                    LastName = "Anderson",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1985, 5, 15), DateTimeKind.Utc),
                    Gender = "Female",
                    Email = "alice.anderson@email.com",
                    Address = "123 Main St, City, State",
                    BloodType = "O+",
                    Allergies = "Penicillin",
                    ChronicConditions = "None",
                    IsActive = true
                },
                new Patient
                {
                    Id = Guid.NewGuid(),
                    NationalId = "0987654321",
                    PhoneNumber = "+1-555-0101",
                    FirstName = "Bob",
                    LastName = "Brown",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1970, 8, 22), DateTimeKind.Utc),
                    Gender = "Male",
                    Email = "bob.brown@email.com",
                    Address = "456 Oak Ave, City, State",
                    BloodType = "A+",
                    Allergies = "None",
                    ChronicConditions = "Hypertension, Diabetes Type 2",
                    IsActive = true
                },
                new Patient
                {
                    Id = Guid.NewGuid(),
                    NationalId = "1122334455",
                    PhoneNumber = "+1-555-0102",
                    FirstName = "Carol",
                    LastName = "Clark",
                    DateOfBirth = DateTime.SpecifyKind(new DateTime(1992, 3, 10), DateTimeKind.Utc),
                    Gender = "Female",
                    Email = "carol.clark@email.com",
                    Address = "789 Pine Rd, City, State",
                    BloodType = "B+",
                    Allergies = "Latex",
                    ChronicConditions = "Asthma",
                    IsActive = true
                }
            };

            context.Patients.AddRange(patients);
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded {Count} patients", patients.Length);
        }
    }
}
