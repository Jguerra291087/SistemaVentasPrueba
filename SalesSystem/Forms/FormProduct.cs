using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem
{
    public partial class FormProduct : Form
    {
        private readonly IProductsService _productsService;
        private int _currentPage = 1;
        private int _pageSize = 25;
        private bool _loadingProducts;

        public FormProduct(IProductsService productsService)
        {
            _productsService = productsService;
            InitializeComponent();
            ConfigureGrid();
            cboPageSizeProducts.Items.AddRange(new object[] { 10, 25, 50, 100 });
            // Evitar doble carga: no disparar SelectedIndexChanged al asignar el valor inicial
            cboPageSizeProducts.SelectedIndexChanged -= CboPageSizeProducts_SelectedIndexChanged;
            cboPageSizeProducts.SelectedIndex = 0;
            cboPageSizeProducts.SelectedIndexChanged += CboPageSizeProducts_SelectedIndexChanged;
        }

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
        }

        private async void BtnRefresh_Click(object? sender, EventArgs e)
        {
            await LoadPageAsync();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadPageAsync();
        }

        private async void CboPageSizeProducts_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (int.TryParse(cboPageSizeProducts.SelectedItem?.ToString(), out var size))
            {
                _pageSize = size;
                _currentPage = 1;
                await LoadPageAsync();
            }
        }

        private async void BtnPrevProducts_Click(object? sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadPageAsync();
            }
        }

        private async void BtnNextProducts_Click(object? sender, EventArgs e)
        {
            _currentPage++;
            await LoadPageAsync();
        }

        private async Task LoadPageAsync()
        {
            if (_loadingProducts) return;
            _loadingProducts = true;
            try
            {
                Cursor = Cursors.WaitCursor;
                var paged = await _productsService.GetPagedAsync(_currentPage, _pageSize);
                if (paged.Items.Count == 0 && paged.TotalCount > 0 && _currentPage > 1)
                {
                    _currentPage = paged.TotalPages;
                    _loadingProducts = false;
                    await LoadPageAsync();
                    return;
                }
                dgvProducts.DataSource = null;
                dgvProducts.DataSource = paged.Items.ToList();
                var totalPages = Math.Max(1, paged.TotalPages);
                lblPageInfoProducts.Text = $"Página {paged.Page} de {totalPages} (mostrando {paged.Items.Count} de {paged.TotalCount})";
                btnPrevProducts.Enabled = paged.HasPreviousPage;
                btnNextProducts.Enabled = paged.HasNextPage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loadingProducts = false;
                Cursor = Cursors.Default;
            }
        }

        private async void BtnNew_Click(object? sender, EventArgs e)
        {
            using var form = new FormProductEdit(null);
            if (form.ShowDialog() != DialogResult.OK) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                await _productsService.CreateAsync(form.ProductName, form.ProductPrice, form.ProductStock, form.ProductImagePath);
                await LoadPageAsync();
                MessageBox.Show("Producto creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            var product = GetSelectedProduct();
            if (product == null)
            {
                MessageBox.Show("Seleccione un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var form = new FormProductEdit(product);
            if (form.ShowDialog() != DialogResult.OK) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                await _productsService.UpdateAsync(product.Id, form.ProductName, form.ProductPrice, form.ProductStock, form.ProductImagePath);
                await LoadPageAsync();
                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            var product = GetSelectedProduct();
            if (product == null)
            {
                MessageBox.Show("Seleccione un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"¿Eliminar el producto \"{product.Name}\"?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                Cursor = Cursors.WaitCursor;
                await _productsService.DeleteAsync(product.Id);
                await LoadPageAsync();
                MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private Products? GetSelectedProduct()
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is Products p)
                return p;
            return null;
        }

        private void btnCloseProduct_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
