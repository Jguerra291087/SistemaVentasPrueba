using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem
{
    public partial class FormSales : Form
    {
        private readonly IProductsService _productsService;
        private readonly ISalesService _salesService;
        private List<Products> _products = new();
        private readonly List<SaleItemRow> _saleItems = new();
        private int _currentPageSales = 1;
        private int _pageSizeSales = 10;

        public FormSales(IProductsService productsService, ISalesService salesService)
        {
            _productsService = productsService;
            _salesService = salesService;
            InitializeComponent();
            cboProduct.DisplayMember = "Name";
            cboProduct.ValueMember = "Id";
            cboPageSizeSales.Items.AddRange(new object[] { 10, 25, 50, 100 });
            cboPageSizeSales.SelectedIndex = 0;
            ConfigureGrid();
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cboProduct.SelectedItem is not Products product) return;
            var qty = (int)numQty.Value;
            if (qty <= 0) return;
            if (!product.HasEnoughStock(qty))
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {product.Stock}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var lineTotal = product.Price * qty;
            _saleItems.Add(new SaleItemRow(product.Id, product.Name, qty, product.Price, lineTotal));
            RefreshSaleGrid();
            numQty.Value = 1;
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_saleItems.Count == 0)
            {
                MessageBox.Show("Agregue al menos un ítem a la venta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Cursor = Cursors.WaitCursor;
                var items = _saleItems.Select(x => new SaleItemInput(x.ProductId, x.Quantity)).ToList();
                await _salesService.CreateSaleAsync(items);
                _saleItems.Clear();
                RefreshSaleGrid();
                LoadProductsCombo();
                MessageBox.Show("Venta registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ConfigureGrid()
        {
            dgvSales.AutoGenerateColumns = false;
            // Asegurar que no se muestre la columna ProductId
            var col = dgvSales.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.DataPropertyName == "ProductId");
            if (col != null)
                dgvSales.Columns.Remove(col);
        }

        private async void LoadProductsCombo()
        {
            try
            {
                _products = (await _productsService.GetAllAsync()).ToList();
                cboProduct.DataSource = _products.Where(p => p.Stock > 0).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadProductsCombo();
        }

        private void RefreshSaleGrid()
        {
            var totalCount = _saleItems.Count;
            var totalPages = _pageSizeSales > 0 ? Math.Max(1, (int)Math.Ceiling(totalCount / (double)_pageSizeSales)) : 1;
            if (_currentPageSales > totalPages)
                _currentPageSales = totalPages;
            var pageItems = _saleItems
                .Skip((_currentPageSales - 1) * _pageSizeSales)
                .Take(_pageSizeSales)
                .ToList();
            dgvSales.DataSource = null;
            dgvSales.DataSource = pageItems;
            lblTotal.Text = $"Total: ${_saleItems.Sum(x => x.LineTotal):N2}";
            lblPageInfoSales.Text = $"Página {_currentPageSales} de {totalPages} (mostrando {pageItems.Count} de {totalCount})";
            btnPrevSales.Enabled = _currentPageSales > 1;
            btnNextSales.Enabled = _currentPageSales < totalPages;
        }

        private void CboPageSizeSales_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (int.TryParse(cboPageSizeSales.SelectedItem?.ToString(), out var size))
            {
                _pageSizeSales = size;
                _currentPageSales = 1;
                RefreshSaleGrid();
            }
        }

        private void BtnPrevSales_Click(object? sender, EventArgs e)
        {
            if (_currentPageSales > 1)
            {
                _currentPageSales--;
                RefreshSaleGrid();
            }
        }

        private void BtnNextSales_Click(object? sender, EventArgs e)
        {
            var totalPages = _pageSizeSales > 0 ? Math.Max(1, (int)Math.Ceiling(_saleItems.Count / (double)_pageSizeSales)) : 1;
            if (_currentPageSales < totalPages)
            {
                _currentPageSales++;
                RefreshSaleGrid();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            _saleItems.Clear();
            _currentPageSales = 1;
            RefreshSaleGrid();
            LoadProductsCombo();
            numQty.Value = 1;
        }

        private void BtnCloseSales_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private record SaleItemRow(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
    }
}
