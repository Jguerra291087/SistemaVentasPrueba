namespace SalesSystem
{
    partial class FormProduct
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
            colProductId = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colProductPrice = new DataGridViewTextBoxColumn();
            colProductStock = new DataGridViewTextBoxColumn();
            colProductImagePath = new DataGridViewTextBoxColumn();
            panelPropducts = new Panel();
            btnNew = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnCloseProduct = new Button();
            dgvProducts = new DataGridView();
            panel1 = new Panel();
            lblPageSizeProducts = new Label();
            cboPageSizeProducts = new ComboBox();
            lblPageInfoProducts = new Label();
            btnPrevProducts = new Button();
            btnNextProducts = new Button();
            panelPropducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // colProductId
            // 
            colProductId.DataPropertyName = "Id";
            colProductId.Name = "colProductId";
            colProductId.ReadOnly = true;
            colProductId.Visible = false;
            // 
            // colProductName
            // 
            colProductName.DataPropertyName = "Name";
            colProductName.HeaderText = "Nombre";
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            colProductName.Width = 200;
            // 
            // colProductPrice
            // 
            colProductPrice.DataPropertyName = "Price";
            colProductPrice.HeaderText = "Precio";
            colProductPrice.Name = "colProductPrice";
            colProductPrice.ReadOnly = true;
            // 
            // colProductStock
            // 
            colProductStock.DataPropertyName = "Stock";
            colProductStock.HeaderText = "Stock";
            colProductStock.Name = "colProductStock";
            colProductStock.ReadOnly = true;
            colProductStock.Width = 80;
            // 
            // colProductImagePath
            // 
            colProductImagePath.DataPropertyName = "ImagePath";
            colProductImagePath.HeaderText = "Imagen";
            colProductImagePath.Name = "colProductImagePath";
            colProductImagePath.ReadOnly = true;
            colProductImagePath.Width = 150;
            // 
            // panelPropducts
            // 
            panelPropducts.Controls.Add(btnNew);
            panelPropducts.Controls.Add(btnEdit);
            panelPropducts.Controls.Add(btnDelete);
            panelPropducts.Controls.Add(btnRefresh);
            panelPropducts.Dock = DockStyle.Top;
            panelPropducts.Location = new Point(0, 0);
            panelPropducts.Name = "panelPropducts";
            panelPropducts.Size = new Size(668, 100);
            panelPropducts.TabIndex = 0;
            // 
            // btnNew
            // 
            btnNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNew.Location = new Point(10, 35);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(90, 28);
            btnNew.TabIndex = 0;
            btnNew.Text = "Nuevo";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += BtnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.Location = new Point(110, 35);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 28);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Editar";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.Location = new Point(210, 35);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 28);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Eliminar";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.Location = new Point(310, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 28);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Actualizar";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // btnCloseProduct
            // 
            btnCloseProduct.Location = new Point(558, 46);
            btnCloseProduct.Name = "btnCloseProduct";
            btnCloseProduct.Size = new Size(90, 28);
            btnCloseProduct.TabIndex = 4;
            btnCloseProduct.Text = "Cerrar";
            btnCloseProduct.Click += btnCloseProduct_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colProductId, colProductName, colProductPrice, colProductStock, colProductImagePath });
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(0, 100);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(668, 336);
            dgvProducts.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblPageSizeProducts);
            panel1.Controls.Add(cboPageSizeProducts);
            panel1.Controls.Add(lblPageInfoProducts);
            panel1.Controls.Add(btnPrevProducts);
            panel1.Controls.Add(btnCloseProduct);
            panel1.Controls.Add(btnNextProducts);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 336);
            panel1.Name = "panel1";
            panel1.Size = new Size(668, 100);
            panel1.TabIndex = 2;
            // 
            // lblPageSizeProducts
            // 
            lblPageSizeProducts.AutoSize = true;
            lblPageSizeProducts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageSizeProducts.Location = new Point(200, 10);
            lblPageSizeProducts.Name = "lblPageSizeProducts";
            lblPageSizeProducts.Size = new Size(78, 15);
            lblPageSizeProducts.TabIndex = 0;
            lblPageSizeProducts.Text = "Pág. tamaño:";
            // 
            // cboPageSizeProducts
            // 
            cboPageSizeProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSizeProducts.FormattingEnabled = true;
            cboPageSizeProducts.Location = new Point(290, 7);
            cboPageSizeProducts.Name = "cboPageSizeProducts";
            cboPageSizeProducts.Size = new Size(55, 23);
            cboPageSizeProducts.TabIndex = 1;
            cboPageSizeProducts.SelectedIndexChanged += CboPageSizeProducts_SelectedIndexChanged;
            // 
            // lblPageInfoProducts
            // 
            lblPageInfoProducts.AutoSize = true;
            lblPageInfoProducts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageInfoProducts.Location = new Point(10, 10);
            lblPageInfoProducts.Name = "lblPageInfoProducts";
            lblPageInfoProducts.Size = new Size(80, 15);
            lblPageInfoProducts.TabIndex = 2;
            lblPageInfoProducts.Text = "Página 0 de 0";
            // 
            // btnPrevProducts
            // 
            btnPrevProducts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrevProducts.Location = new Point(12, 48);
            btnPrevProducts.Name = "btnPrevProducts";
            btnPrevProducts.Size = new Size(75, 26);
            btnPrevProducts.TabIndex = 3;
            btnPrevProducts.Text = "Anterior";
            btnPrevProducts.UseVisualStyleBackColor = true;
            btnPrevProducts.Click += BtnPrevProducts_Click;
            // 
            // btnNextProducts
            // 
            btnNextProducts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNextProducts.Location = new Point(92, 48);
            btnNextProducts.Name = "btnNextProducts";
            btnNextProducts.Size = new Size(75, 26);
            btnNextProducts.TabIndex = 4;
            btnNextProducts.Text = "Siguiente";
            btnNextProducts.UseVisualStyleBackColor = true;
            btnNextProducts.Click += BtnNextProducts_Click;
            // 
            // FormProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(668, 436);
            Controls.Add(panel1);
            Controls.Add(dgvProducts);
            Controls.Add(panelPropducts);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProduct";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Productos";
            panelPropducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPageSizeProducts;
        private ComboBox cboPageSizeProducts;
        private Label lblPageInfoProducts;
        private Button btnPrevProducts;
        private Button btnNextProducts;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colProductPrice;
        private DataGridViewTextBoxColumn colProductStock;
        private DataGridViewTextBoxColumn colProductImagePath;
        private Panel panelPropducts;
        private Button btnNew;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnCloseProduct;
        private DataGridView dgvProducts;
        private Panel panel1;
    }
}