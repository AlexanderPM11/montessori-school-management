using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    public static class SuperAdminUser2
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            await DemoUserSeedHelper.UpsertAsync(userManager, new DemoUserSeed
            {
                UserName = "ejemplo.correo.05.superadmin",
                LegacyUserName = "AneudysCamp",
                Email = "ejemplo.correo.05.superadmin@ejemplo.com",
                LegacyEmail = "gateguard@democampus.com",
                FirstName = "Ejemplo",
                LastName = "Correo 05 SuperAdmin",
                PhoneNumber = "809-000-0005",
                Address = "Dirección de ejemplo 05",
                IdentificationId = "000-000000-0005",
                Gender = 1,
                Roles = new[]
                {
                    Roles.SuperAdmin.ToString(),
                    Roles.Admin.ToString(),
                    Roles.Rector.ToString(),
                    Roles.Profesor.ToString(),
                    Roles.Cordinador.ToString(),
                    Roles.Secretario.ToString(),
                    Roles.Padre_Tutor.ToString(),
                    Roles.Basico.ToString()
                }
            });
        }
    }
}
