using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    public static class SuperAdminUser3
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            await DemoUserSeedHelper.UpsertAsync(userManager, new DemoUserSeed
            {
                UserName = "ejemplo.correo.06.superadmin",
                LegacyUserName = "oficina",
                Email = "ejemplo.correo.06.superadmin@ejemplo.com",
                LegacyEmail = "oficina@democampus.com",
                FirstName = "Ejemplo",
                LastName = "Correo 06 SuperAdmin",
                PhoneNumber = "809-000-0006",
                Address = "Dirección de ejemplo 06",
                IdentificationId = "000-000000-0006",
                Gender = 0,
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
