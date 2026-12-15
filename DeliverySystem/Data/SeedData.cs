using Microsoft.AspNetCore.Identity;

namespace DeliverySystem.Data
{
    public static class SeedData
    {
        public static readonly string[] Roles = new[]
        {
            "Покупатель",
            "Продавец",
            "Администратор",
            "Оператор БАС",
            "Диспетчер логистики",
            "Водитель/курьер"
        };

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}