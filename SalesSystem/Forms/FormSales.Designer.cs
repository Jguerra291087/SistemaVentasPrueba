namespace SalesSystem
{
    partial class FormSales
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSales = new Panel();
            lblProduct = new Label();
            cboProduct = new ComboBox();
            lblQty = new Label();
            numQty = new NumericUpDown();
            btnAdd = new Button();
            btnClear = new Button();
            lblTotal = new Label();
            btnSave = new Button();
            btnCloseSales = new Button();
            colProductName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            colLineTotal = new DataGridViewTextBoxColumn();
            dgvSales = new DataGridView();
            panel1 = new Panel();
            lblPageInfoSales = new Label();
            btnPrevSales = new Button();
            btnNextSales = new Button();
            lblPageSizeSales = new Label();
            cboPageSizeSales = new ComboBox();
            panelSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelSales
            // 
            panelSales.Controls.Add(lblProduct);
            panelSales.Controls.Add(cboProduct);
            panelSales.Controls.Add(lblQty);
            panelSales.Controls.Add(numQty);
            panelSales.Controls.Add(btnAdd);
            panelSales.Controls.Add(btnClear);
            panelSales.Controls.Add(lblTotal);
            panelSales.Dock = DockStyle.Top;
            panelSales.Location = new Point(0, 0);
            panelSales.Name = "panelSales";
            panelSales.Size = new Size(668, 100);
            panelSales.TabIndex = 0;
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.Location = new Point(10, 15);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(61, 15);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "Producto:";
            // 
            // cboProduct
            // 
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduct.FormattingEnabled = true;
            cboProduct.Location = new Point(80, 12);
            cboProduct.Name = "cboProduct";
            cboProduct.Size = new Size(250, 23);
            cboProduct.TabIndex = 1;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQty.Location = new Point(340, 15);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(58, 15);
            lblQty.TabIndex = 2;
            lblQty.Text = "Cantidad:";
            // 
            // numQty
            // 
            numQty.Location = new Point(410, 12);
            numQty.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(70, 23);
            numQty.TabIndex = 2;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.Location = new Point(558, 54);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 28);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Agregar";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.Location = new Point(472, 54);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(80, 28);
            btnClear.TabIndex = 5;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(12, 67);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(71, 15);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total: $0.00";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.Location = new Point(452, 46);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 28);
            btnSave.TabIndex = 4;
            btnSave.Text = "Guardar venta";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCloseSales
            // 
            btnCloseSales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCloseSales.Location = new Point(558, 46);
            btnCloseSales.Name = "btnCloseSales";
            btnCloseSales.Size = new Size(90, 28);
            btnCloseSales.TabIndex = 6;
            btnCloseSales.Text = "Cerrar";
            btnCloseSales.UseVisualStyleBackColor = true;
            btnCloseSales.Click += BtnCloseSales_Click;
            // 
            // colProductName
            // 
            colProductName.DataPropertyName = "ProductName";
            colProductName.HeaderText = "Producto";
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            colProductName.Width = 250;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "Cantidad";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 80;
            // 
            // colUnitPrice
            // 
            colUnitPrice.DataPropertyName = "UnitPrice";
            colUnitPrice.HeaderText = "Precio unit.";
            colUnitPrice.Name = "colUnitPrice";
            colUnitPrice.ReadOnly = true;
            // 
            // colLineTotal
            // 
            colLineTotal.DataPropertyName = "LineTotal";
            colLineTotal.HeaderText = "Subtotal";
            colLineTotal.Name = "colLineTotal";
            colLineTotal.ReadOnly = true;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { colProductName, colQuantity, colUnitPrice, colLineTotal });
            dgvSales.Dock = DockStyle.Fill;
            dgvSales.Location = new Point(0, 100);
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(668, 336);
            dgvSales.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblPageInfoSales);
            panel1.Controls.Add(btnPrevSales);
            panel1.Controls.Add(btnNextSales);
            panel1.Controls.Add(lblPageSizeSales);
            panel1.Controls.Add(cboPageSizeSales);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnCloseSales);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 336);
            panel1.Name = "panel1";
            panel1.Size = new Size(668, 100);
            panel1.TabIndex = 2;
            // 
            // lblPageInfoSales
            // 
            lblPageInfoSales.AutoSize = true;
            lblPageInfoSales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageInfoSales.Location = new Point(10, 10);
            lblPageInfoSales.Name = "lblPageInfoSales";
            lblPageInfoSales.Size = new Size(80, 15);
            lblPageInfoSales.TabIndex = 2;
            lblPageInfoSales.Text = "Página 0 de 0";
            // 
            // btnPrevSales
            // 
            btnPrevSales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrevSales.Location = new Point(12, 48);
            btnPrevSales.Name = "btnPrevSales";
            btnPrevSales.Size = new Size(75, 26);
            btnPrevSales.TabIndex = 3;
            btnPrevSales.Text = "Anterior";
            btnPrevSales.UseVisualStyleBackColor = true;
            btnPrevSales.Click += BtnPrevSales_Click;
            // 
            // btnNextSales
            // 
            btnNextSales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNextSales.Location = new Point(92, 48);
            btnNextSales.Name = "btnNextSales";
            btnNextSales.Size = new Size(75, 26);
            btnNextSales.TabIndex = 4;
            btnNextSales.Text = "Siguiente";
            btnNextSales.UseVisualStyleBackColor = true;
            btnNextSales.Click += BtnNextSales_Click;
            // 
            // lblPageSizeSales
            // 
            lblPageSizeSales.AutoSize = true;
            lblPageSizeSales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageSizeSales.Location = new Point(200, 10);
            lblPageSizeSales.Name = "lblPageSizeSales";
            lblPageSizeSales.Size = new Size(78, 15);
            lblPageSizeSales.TabIndex = 0;
            lblPageSizeSales.Text = "Pág. tamaño:";
            // 
            // cboPageSizeSales
            // 
            cboPageSizeSales.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSizeSales.FormattingEnabled = true;
            cboPageSizeSales.Location = new Point(290, 7);
            cboPageSizeSales.Name = "cboPageSizeSales";
            cboPageSizeSales.Size = new Size(55, 23);
            cboPageSizeSales.TabIndex = 1;
            cboPageSizeSales.SelectedIndexChanged += CboPageSizeSales_SelectedIndexChanged;
            // 
            // FormSales
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(668, 436);
            Controls.Add(panel1);
            Controls.Add(dgvSales);
            Controls.Add(panelSales);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSales";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar Ventas";
            panelSales.ResumeLayout(false);
            panelSales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSales;
        private Label lblProduct;
        private ComboBox cboProduct;
        private Label lblQty;
        private NumericUpDown numQty;
        private Button btnAdd;
        private Button btnClear;
        private Button btnSave;
        private Button btnCloseSales;
        private Label lblTotal;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colUnitPrice;
        private DataGridViewTextBoxColumn colLineTotal;
        private DataGridView dgvSales;
        private Panel panel1;
        private Label lblPageSizeSales;
        private ComboBox cboPageSizeSales;
        private Label lblPageInfoSales;
        private Button btnPrevSales;
        private Button btnNextSales;
    }
}