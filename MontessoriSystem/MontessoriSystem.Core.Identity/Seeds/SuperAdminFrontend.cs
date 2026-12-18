using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    public static class SuperAdminFrontend
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            await DemoUserSeedHelper.UpsertAsync(userManager, new DemoUserSeed
            {
                UserName = "ejemplo.correo.03.frontend",
                LegacyUserName = "FrontendAdmin",
                Email = "ejemplo.correo.03.frontend@ejemplo.com",
                LegacyEmail = "frontend@democampus.com",
                FirstName = "Ejemplo",
                LastName = "Correo 03 Frontend",
                PhoneNumber = "809-000-0003",
                Address = "Dirección de ejemplo 03",
                IdentificationId = "000-000000-0003",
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
