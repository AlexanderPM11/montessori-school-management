using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    public static class TeacherDefault
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            await DemoUserSeedHelper.UpsertAsync(userManager, new DemoUserSeed
            {
                UserName = "ejemplo.correo.07.profesor",
                LegacyUserName = "TeacherDefaultUser",
                Email = "ejemplo.correo.07.profesor@ejemplo.com",
                LegacyEmail = "teacher@democampus.com",
                FirstName = "Ejemplo",
                LastName = "Correo 07 Profesor",
                PhoneNumber = "809-000-0007",
                Address = "Dirección de ejemplo 07",
                IdentificationId = "000-000000-0007",
                Gender = 1,
                Roles = new[]
                {
                    Roles.Profesor.ToString()
                }
            });
        }
    }
}
