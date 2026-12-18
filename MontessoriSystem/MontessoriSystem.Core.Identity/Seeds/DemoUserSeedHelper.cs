using Microsoft.AspNetCore.Identity;
using MontessoriSystem.Infrastructure.Identity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MontessoriSystem.Infrastructure.Identity.Seeds
{
    internal static class DemoUserSeedHelper
    {
        internal static async Task UpsertAsync(
            UserManager<ApplicationUser> userManager,
            DemoUserSeed seed)
        {
            var user = await FindExistingAsync(userManager, seed);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = seed.UserName,
                    Email = seed.Email,
                    FirstName = seed.FirstName,
                    LastName = seed.LastName,
                    EmailConfirmed = true,
                    PhoneNumber = seed.PhoneNumber,
                    PhoneNumberConfirmed = true,
                    Addres = seed.Address,
                    Statu = true,
                    Gender = seed.Gender,
                    IdentificationId = seed.IdentificationId,
                    Estado = true
                };

                var createResult = await userManager.CreateAsync(user, "123Pass$$word!");
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"No se pudo crear el usuario de ejemplo {seed.Email}: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                user.UserName = seed.UserName;
                user.Email = seed.Email;
                user.FirstName = seed.FirstName;
                user.LastName = seed.LastName;
                user.EmailConfirmed = true;
                user.PhoneNumber = seed.PhoneNumber;
                user.PhoneNumberConfirmed = true;
                user.Addres = seed.Address;
                user.Statu = true;
                user.Gender = seed.Gender;
                user.IdentificationId = seed.IdentificationId;
                user.Estado = true;

                var updateResult = await userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"No se pudo actualizar el usuario de ejemplo {seed.Email}: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
                }
            }

            var currentRoles = await userManager.GetRolesAsync(user);
            foreach (var role in seed.Roles)
            {
                if (!currentRoles.Contains(role))
                {
                    var roleResult = await userManager.AddToRoleAsync(user, role);
                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"No se pudo asignar el rol {role} al usuario de ejemplo {seed.Email}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        private static async Task<ApplicationUser> FindExistingAsync(
            UserManager<ApplicationUser> userManager,
            DemoUserSeed seed)
        {
            return await userManager.FindByEmailAsync(seed.Email)
                ?? await userManager.FindByNameAsync(seed.UserName)
                ?? await userManager.FindByEmailAsync(seed.LegacyEmail)
                ?? await userManager.FindByNameAsync(seed.LegacyUserName);
        }
    }

    internal sealed class DemoUserSeed
    {
        public string UserName { get; init; }
        public string LegacyUserName { get; init; }
        public string Email { get; init; }
        public string LegacyEmail { get; init; }
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public string PhoneNumber { get; init; }
        public string Address { get; init; }
        public string IdentificationId { get; init; }
        public int Gender { get; init; }
        public IReadOnlyList<string> Roles { get; init; }
    }
}
