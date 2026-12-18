using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    public static class SuperAdminUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            await DemoUserSeedHelper.UpsertAsync(userManager, new DemoUserSeed
            {
                UserName = "ejemplo.correo.04.superadmin",
                LegacyUserName = "OwnerUser",
                Email = "ejemplo.correo.04.superadmin@ejemplo.com",
                LegacyEmail = "superadmin@democampus.com",
                FirstName = "Ejemplo",
                LastName = "Correo 04 SuperAdmin",
                PhoneNumber = "809-000-0004",
                Address = "Dirección de ejemplo 04",
                IdentificationId = "000-000000-0004",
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
