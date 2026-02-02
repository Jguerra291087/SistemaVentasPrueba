using SalesSystem.Domain.Entities;

namespace SalesSystem
{
    public partial class FormProductEdit : Form
    {
        private readonly Products? _product;
        public string ProductName => txtName.Text.Trim();
        public decimal ProductPrice => numPrice.Value;
        public int ProductStock => (int)numStock.Value;
        public string? ProductImagePath => string.IsNullOrWhiteSpace(txtImagePath.Text) ? null : txtImagePath.Text.Trim();

        public FormProductEdit(Products? product)
        {
            _product = product;
            InitializeComponent();
            if (product != null)
            {
                Text = "Editar producto";
                txtName.Text = product.Name;
                // Ajustar Maximum si el precio del producto lo supera (evita recorte al cargar)
                if (product.Price > numPrice.Maximum)
                    numPrice.Maximum = product.Price;
                numPrice.Value = Math.Max(product.Price, numPrice.Minimum);
                numStock.Value = Math.Min(Math.Max(product.Stock, 0), 999999);
                txtImagePath.Text = product.ImagePath ?? "";
                LoadImageIntoPreview(product.ImagePath);
            }
            else
            {
                Text = "Nuevo producto";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numPrice.Value < 0)
            {
                MessageBox.Show("El precio no puede ser negativo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numStock.Value < 0)
            {
                MessageBox.Show("El stock no puede ser negativo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnBrowseImage_Click(object? sender, EventArgs e)
        {
            if (openFileDialogImage.ShowDialog() != DialogResult.OK)
                return;
            var path = openFileDialogImage.FileName;
            txtImagePath.Text = path;
            LoadImageIntoPreview(path);
        }

        private void LoadImageIntoPreview(string? path)
        {
            picProduct.Image?.Dispose();
            picProduct.Image = null;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return;
            try
            {
                picProduct.Image = Image.FromFile(path);
            }
            catch
            {
                MessageBox.Show("No se pudo cargar la imagen.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
