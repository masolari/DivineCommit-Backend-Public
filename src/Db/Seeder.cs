using La_Divine.Src.Model;

namespace La_Divine.Src.Db
{
    /// <summary>
    /// Clase encargada de poblar (seed) la base de datos con información inicial indispensable.
    /// Genera los roles por defecto y el primer usuario administrador si la base de datos está vacía.
    /// </summary>
    public class Seeder
    {
        /// <summary>
        /// Ejecuta la inyección de datos iniciales de forma asíncrona.
        /// </summary>
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            // Entorno seguro para solicitar servicios de Entity Framework
            using var scope = serviceProvider.CreateScope();
            
            // Instancia del contexto de la base de datos
            var context = scope.ServiceProvider.GetRequiredService<ContextDb>();

            if (!context.Roles.Any())
            {
                // Lista de roles fundamentales del sistema
                var roles = new List<Role>
                {
                    new Role { Name = "Admin" },
                    new Role { Name = "User" }
                };
                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }

            if (!context.Users.Any())
            {
                // Referencia al rol de administrador
                var adminRole = context.Roles.FirstOrDefault(r => r.Name == "Admin");

                // Credenciales del administrador inyectadas desde variables de entorno (nunca hardcodeadas)
                var adminEmail = Environment.GetEnvironmentVariable("ADMIN_EMAIL");
                var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

                if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                    throw new InvalidOperationException("Las variables ADMIN_EMAIL y ADMIN_PASSWORD deben estar definidas para crear el administrador inicial.");

                // Objeto del primer usuario administrador del sistema
                var adminUser = new User
                {
                    Name = "Administrador",
                    Email = adminEmail,
                    Password = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                    Status = true,
                    RoleId = adminRole!.Id
                };

                await context.Users.AddAsync(adminUser);
                await context.SaveChangesAsync();

                Console.WriteLine($"Usuario administrador inicial creado: {adminUser.Email}");
            }
        }
    }
}