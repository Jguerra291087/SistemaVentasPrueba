using SalesSystem.Application.Interfaces;

namespace SalesSystem
{
    public partial class FormLogin : Form
    {
        private readonly IAuthService _authService;

        public FormLogin(IAuthService authService)
        {
            _authService = authService;
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ingrese usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Cursor = Cursors.WaitCursor;
                var result = await _authService.LoginAsync(username, password);
                if (result.Success && result.Token != null && result.UserId.HasValue && result.Username != null)
                {
                    SessionContext.Token = result.Token;
                    SessionContext.UserId = result.UserId;
                    SessionContext.Username = result.Username;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(result.Message ?? "Error al iniciar sesión.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
