using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    public static class DefaultBasicUser
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
        {
            await DemoUserSeedHelper.UpsertAsync(userManager, new DemoUserSeed
            {
                UserName = "ejemplo.correo.02.basico",
                LegacyUserName = "basicuser",
                Email = "ejemplo.correo.02.basico@ejemplo.com",
                LegacyEmail = "basic@democampus.com",
                FirstName = "Ejemplo",
                LastName = "Correo 02 Basico",
                PhoneNumber = "809-000-0002",
                Address = "Dirección de ejemplo 02",
                IdentificationId = "000-000000-0002",
                Gender = 1,
                Roles = new[]
                {
                    Roles.Basico.ToString()
                }
            });
        }
    }
}
