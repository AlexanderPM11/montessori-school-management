using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    public static class AdminUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            await DemoUserSeedHelper.UpsertAsync(userManager, new DemoUserSeed
            {
                UserName = "ejemplo.correo.01.admin",
                LegacyUserName = "AdminUser",
                Email = "ejemplo.correo.01.admin@ejemplo.com",
                LegacyEmail = "admin@democampus.com",
                FirstName = "Ejemplo",
                LastName = "Correo 01 Admin",
                PhoneNumber = "809-000-0001",
                Address = "Dirección de ejemplo 01",
                IdentificationId = "000-000000-0001",
                Gender = 1,
                Roles = new[]
                {
                    Roles.Admin.ToString(),
                    Roles.Profesor.ToString(),
                    Roles.Basico.ToString()
                }
            });
        }
    }
}
