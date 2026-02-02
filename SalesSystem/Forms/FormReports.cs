using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem
{
    public partial class FormReports : Form
    {
        private readonly ISalesService _salesService;
        private DateTime? _reportFrom;
        private DateTime? _reportTo;
        private int _currentPage = 1;
        private int _pageSize = 25;
        private int _totalCount;
        private decimal _totalAmount;

        public FormReports(ISalesService salesService)
        {
            _salesService = salesService;
            InitializeComponent();
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
            cboPageSize.Items.AddRange(new object[] { 10, 25, 50, 100 });
            cboPageSize.SelectedIndex = 0;
            ConfigureGrid();
        }

        private async void CboPageSize_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (int.TryParse(cboPageSize.SelectedItem?.ToString(), out var size))
            {
                _pageSize = size;
                if (_reportFrom.HasValue && _reportTo.HasValue)
                    await LoadPageAsync(_reportFrom.Value, _reportTo.Value, 1);
            }
        }

        private async void BtnGenerate_Click(object? sender, EventArgs e)
        {
            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date;
            if (from > to)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que 'Hasta'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _reportFrom = from;
            _reportTo = to.AddDays(1).AddTicks(-1);
            _currentPage = 1;
            if (int.TryParse(cboPageSize.SelectedItem?.ToString(), out var size))
                _pageSize = size;
            await LoadPageAsync(_reportFrom.Value, _reportTo.Value, 1);
        }

        private async void BtnPrev_Click(object? sender, EventArgs e)
        {
            if (_reportFrom.HasValue && _reportTo.HasValue && _currentPage > 1)
                await LoadPageAsync(_reportFrom.Value, _reportTo.Value, _currentPage - 1);
        }

        private async void BtnNext_Click(object? sender, EventArgs e)
        {
            if (_reportFrom.HasValue && _reportTo.HasValue)
                await LoadPageAsync(_reportFrom.Value, _reportTo.Value, _currentPage + 1);
        }

        private async Task LoadPageAsync(DateTime from, DateTime to, int page)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var paged = await _salesService.GetSalesByDateRangePagedAsync(from, to, page, _pageSize);
                var summary = await _salesService.GetSalesSummaryByDateRangeAsync(from, to);
                _totalCount = summary.TotalCount;
                _totalAmount = summary.TotalAmount;
                _currentPage = paged.Page;

                dgvReports.DataSource = paged.Items.Select(s =>
                {
                    var dateLocal = s.Date.Kind == DateTimeKind.Utc
                        ? TimeZoneInfo.ConvertTimeFromUtc(s.Date, TimeZoneInfo.Local)
                        : s.Date;
                    var productosDisplay = s.Items != null && s.Items.Count > 0
                        ? string.Join(", ", s.Items.Select(i => $"{i.Product?.Name ?? "N/A"} ({i.Quantity})"))
                        : "";
                    return new SaleReportRow(s.Id, s.Date, dateLocal.ToString("dd/MM/yyyy HH:mm"), s.Total, s.Items?.Sum(i => i.Quantity) ?? 0, productosDisplay);
                }).ToList();

                lblTotalReport.Text = $"Total ventas en el período: ${_totalAmount:N2} ({_totalCount} venta(s))";
                lblPageInfo.Text = $"Página {paged.Page} de {paged.TotalPages} (mostrando {paged.Items.Count} de {paged.TotalCount})";
                btnPrev.Enabled = paged.HasPreviousPage;
                btnNext.Enabled = paged.HasNextPage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ConfigureGrid()
        {
            dgvReports.AutoGenerateColumns = false;
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
            cboPageSize.SelectedIndex = 1;
            _reportFrom = null;
            _reportTo = null;
            _currentPage = 1;
            _pageSize = 25;
            dgvReports.DataSource = null;
            lblTotalReport.Text = "Total ventas: $0.00";
            lblPageInfo.Text = "Página 0 de 0";
            btnPrev.Enabled = false;
            btnNext.Enabled = false;
        }

        private void BtnCloseReports_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private record SaleReportRow(Guid Id, DateTime Date, string DateDisplay, decimal Total, int ItemsCount, string ProductosDisplay);
    }
}
