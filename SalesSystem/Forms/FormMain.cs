using SalesSystem.Application.Interfaces;

namespace SalesSystem
{
    public partial class FormMain : Form
    {
        private readonly IProductsService _productsService;
        private readonly ISalesService _salesService;
        private readonly IAuthService _authService;
        private readonly System.Windows.Forms.Timer _sessionTimer;

        public FormMain(IProductsService productsService, ISalesService salesService, IAuthService authService)
        {
            _productsService = productsService;
            _salesService = salesService;
            _authService = authService;
            InitializeComponent();
            _sessionTimer = new System.Windows.Forms.Timer { Interval = 60_000 }; // Revisar cada 1 minuto
            _sessionTimer.Tick += SessionTimer_Tick;
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FormProduct(_productsService);
            frm.ShowDialog();
        }

        private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FormSales(_productsService, _salesService);
            frm.ShowDialog();
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new FormReports(_salesService);
            frm.ShowDialog();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(SessionContext.Username))
                Text = $"SalesSystem - Usuario: {SessionContext.Username}";
            _sessionTimer.Start();
        }

        private void SessionTimer_Tick(object? sender, EventArgs e)
        {
            if (_authService.ValidateToken(SessionContext.Token))
                return;
            _sessionTimer.Stop();
            _sessionTimer.Dispose();
            SessionContext.Clear();
            SessionContext.ReopenLogin = true;
            MessageBox.Show("Su sesión ha expirado. Por favor, inicie sesión nuevamente.", "Sesión expirada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _sessionTimer.Stop();
            _sessionTimer.Dispose();
            SessionContext.Clear();
            SessionContext.ReopenLogin = false;
            this.Close();
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _sessionTimer.Stop();
            _sessionTimer.Dispose();
            SessionContext.Clear();
            SessionContext.ReopenLogin = true;
            MessageBox.Show("Sesión cerrada correctamente.", "Cerrar sesión", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}