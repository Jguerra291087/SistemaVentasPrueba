using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Application.Services;
using SalesSystem.Infrastructure.Data;
using SalesSystem.Infrastructure.Repositories;
using SalesSystem.Infrastructure.Security;

namespace SalesSystem.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var connectionString = "Server=localhost\\SQLEXPRESS;Database=SalesSystem;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";
        var optionsBuilder = new DbContextOptionsBuilder<SaleSystemDbContext>();
        optionsBuilder.UseSqlServer(connectionString);
        var context = new SaleSystemDbContext(optionsBuilder.Options);
        var unitOfWork = new UnitOfWork(context);
        IPasswordHasher passwordHasher = new BCryptPasswordHasher();

        // Usuario inicial: si no hay usuarios, se crea admin / admin.
        try
        {
            DbSeed.EnsureAdminUserAsync(unitOfWork, passwordHasher).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo verificar el usuario inicial: {ex.Message}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        IAuthService authService = new JwtTokenService(unitOfWork, passwordHasher);
        IProductsService productsService = new ProductsServices(unitOfWork);
        ISalesService salesService = new SalesServices(unitOfWork);

        while (true)
        {
            using (var loginForm = new FormLogin(authService))
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    break;
                if (!authService.ValidateToken(SessionContext.Token))
                {
                    MessageBox.Show("Sesión inválida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }
            }

            SessionContext.ReopenLogin = false;
            using (var mainForm = new FormMain(productsService, salesService, authService))
            {
                System.Windows.Forms.Application.Run(mainForm);
            }

            if (!SessionContext.ReopenLogin)
                break;
        }
    }
}
