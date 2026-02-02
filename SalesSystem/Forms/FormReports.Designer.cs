namespace SalesSystem
{
    partial class FormReports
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
            panelReports = new Panel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            btnGenerate = new Button();
            btnReset = new Button();
            btnCloseReports = new Button();
            dtpTo = new DateTimePicker();
            lblTotalReport = new Label();
            lblPageSize = new Label();
            cboPageSize = new ComboBox();
            lblPageInfo = new Label();
            btnPrev = new Button();
            btnNext = new Button();
            colDateDisplay = new DataGridViewTextBoxColumn();
            colProductos = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colItemsCount = new DataGridViewTextBoxColumn();
            dgvReports = new DataGridView();
            panel1 = new Panel();
            panelReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelReports
            // 
            panelReports.Controls.Add(lblFrom);
            panelReports.Controls.Add(dtpFrom);
            panelReports.Controls.Add(lblTo);
            panelReports.Controls.Add(btnGenerate);
            panelReports.Controls.Add(btnReset);
            panelReports.Controls.Add(dtpTo);
            panelReports.Controls.Add(lblTotalReport);
            panelReports.Dock = DockStyle.Top;
            panelReports.Location = new Point(0, 0);
            panelReports.Name = "panelReports";
            panelReports.Size = new Size(668, 105);
            panelReports.TabIndex = 0;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFrom.Location = new Point(10, 15);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(45, 15);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Desde:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(60, 12);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(120, 23);
            dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTo.Location = new Point(190, 15);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(41, 15);
            lblTo.TabIndex = 2;
            lblTo.Text = "Hasta:";
            // 
            // btnGenerate
            // 
            btnGenerate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerate.Location = new Point(530, 54);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(120, 28);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generar reporte";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += BtnGenerate_Click;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReset.Location = new Point(394, 11);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(80, 28);
            btnReset.TabIndex = 8;
            btnReset.Text = "Limpiar";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += BtnReset_Click;
            // 
            // btnCloseReports
            // 
            btnCloseReports.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCloseReports.Location = new Point(558, 46);
            btnCloseReports.Name = "btnCloseReports";
            btnCloseReports.Size = new Size(90, 28);
            btnCloseReports.TabIndex = 9;
            btnCloseReports.Text = "Cerrar";
            btnCloseReports.UseVisualStyleBackColor = true;
            btnCloseReports.Click += BtnCloseReports_Click;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(240, 12);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(120, 23);
            dtpTo.TabIndex = 2;
            // 
            // lblTotalReport
            // 
            lblTotalReport.AutoSize = true;
            lblTotalReport.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalReport.Location = new Point(12, 66);
            lblTotalReport.Name = "lblTotalReport";
            lblTotalReport.Size = new Size(123, 17);
            lblTotalReport.TabIndex = 7;
            lblTotalReport.Text = "Total ventas: $0.00";
            // 
            // lblPageSize
            // 
            lblPageSize.AutoSize = true;
            lblPageSize.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageSize.Location = new Point(200, 10);
            lblPageSize.Name = "lblPageSize";
            lblPageSize.Size = new Size(78, 15);
            lblPageSize.TabIndex = 5;
            lblPageSize.Text = "Pág. tamaño:";
            // 
            // cboPageSize
            // 
            cboPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSize.FormattingEnabled = true;
            cboPageSize.Location = new Point(290, 7);
            cboPageSize.Name = "cboPageSize";
            cboPageSize.Size = new Size(55, 23);
            cboPageSize.TabIndex = 3;
            cboPageSize.SelectedIndexChanged += CboPageSize_SelectedIndexChanged;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPageInfo.Location = new Point(10, 10);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(80, 15);
            lblPageInfo.TabIndex = 8;
            lblPageInfo.Text = "Página 0 de 0";
            // 
            // btnPrev
            // 
            btnPrev.Enabled = false;
            btnPrev.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrev.Location = new Point(12, 48);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(75, 26);
            btnPrev.TabIndex = 6;
            btnPrev.Text = "Anterior";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += BtnPrev_Click;
            // 
            // btnNext
            // 
            btnNext.Enabled = false;
            btnNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNext.Location = new Point(92, 48);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 26);
            btnNext.TabIndex = 5;
            btnNext.Text = "Siguiente";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += BtnNext_Click;
            // 
            // colDateDisplay
            // 
            colDateDisplay.DataPropertyName = "DateDisplay";
            colDateDisplay.HeaderText = "Fecha";
            colDateDisplay.Name = "colDateDisplay";
            colDateDisplay.ReadOnly = true;
            colDateDisplay.Width = 120;
            // 
            // colProductos
            // 
            colProductos.DataPropertyName = "ProductosDisplay";
            colProductos.HeaderText = "Producto(s)";
            colProductos.Name = "colProductos";
            colProductos.ReadOnly = true;
            colProductos.Width = 280;
            // 
            // colTotal
            // 
            colTotal.DataPropertyName = "Total";
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.Width = 120;
            // 
            // colItemsCount
            // 
            colItemsCount.DataPropertyName = "ItemsCount";
            colItemsCount.HeaderText = "Unidades";
            colItemsCount.Name = "colItemsCount";
            colItemsCount.ReadOnly = true;
            // 
            // dgvReports
            // 
            dgvReports.AllowUserToAddRows = false;
            dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReports.Columns.AddRange(new DataGridViewColumn[] { colDateDisplay, colProductos, colTotal, colItemsCount });
            dgvReports.Dock = DockStyle.Fill;
            dgvReports.Location = new Point(0, 105);
            dgvReports.Name = "dgvReports";
            dgvReports.ReadOnly = true;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.Size = new Size(668, 331);
            dgvReports.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblPageInfo);
            panel1.Controls.Add(btnPrev);
            panel1.Controls.Add(btnNext);
            panel1.Controls.Add(lblPageSize);
            panel1.Controls.Add(cboPageSize);
            panel1.Controls.Add(btnCloseReports);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 336);
            panel1.Name = "panel1";
            panel1.Size = new Size(668, 100);
            panel1.TabIndex = 2;
            // 
            // FormReports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(668, 436);
            Controls.Add(panel1);
            Controls.Add(dgvReports);
            Controls.Add(panelReports);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReports";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reportes";
            panelReports.ResumeLayout(false);
            panelReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelReports;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnGenerate;
        private Button btnReset;
        private Button btnCloseReports;
        private Label lblPageSize;
        private ComboBox cboPageSize;
        private Label lblTotalReport;
        private Label lblPageInfo;
        private Button btnPrev;
        private Button btnNext;
        private DataGridViewTextBoxColumn colDateDisplay;
        private DataGridViewTextBoxColumn colProductos;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colItemsCount;
        private DataGridView dgvReports;
        private Panel panel1;
    }
}