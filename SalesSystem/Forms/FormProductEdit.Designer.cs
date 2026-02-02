namespace SalesSystem
{
    partial class FormProductEdit
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblStock = new Label();
            numStock = new NumericUpDown();
            lblImagePath = new Label();
            txtImagePath = new TextBox();
            btnBrowseImage = new Button();
            picProduct = new PictureBox();
            btnSave = new Button();
            btnCancel = new Button();
            openFileDialogImage = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(56, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Nombre:";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9F);
            txtName.Location = new Point(100, 17);
            txtName.Name = "txtName";
            txtName.Size = new Size(280, 23);
            txtName.TabIndex = 1;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 55);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(45, 15);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Precio:";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Font = new Font("Segoe UI", 9F);
            numPrice.Location = new Point(100, 52);
            numPrice.Maximum = new decimal(new int[] { -727379969, 232, 0, 131072 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(120, 23);
            numPrice.TabIndex = 3;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(20, 90);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(42, 15);
            lblStock.TabIndex = 4;
            lblStock.Text = "Stock:";
            // 
            // numStock
            // 
            numStock.Font = new Font("Segoe UI", 9F);
            numStock.Location = new Point(100, 87);
            numStock.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numStock.Name = "numStock";
            numStock.Size = new Size(120, 23);
            numStock.TabIndex = 5;
            // 
            // lblImagePath
            // 
            lblImagePath.AutoSize = true;
            lblImagePath.Location = new Point(20, 125);
            lblImagePath.Name = "lblImagePath";
            lblImagePath.Size = new Size(80, 15);
            lblImagePath.TabIndex = 6;
            lblImagePath.Text = "Ruta imagen:";
            // 
            // txtImagePath
            // 
            txtImagePath.Location = new Point(100, 122);
            txtImagePath.Name = "txtImagePath";
            txtImagePath.ReadOnly = true;
            txtImagePath.Size = new Size(220, 23);
            txtImagePath.TabIndex = 7;
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBrowseImage.Location = new Point(330, 121);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(100, 25);
            btnBrowseImage.TabIndex = 8;
            btnBrowseImage.Text = "Buscar imagen";
            btnBrowseImage.UseVisualStyleBackColor = true;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // picProduct
            // 
            picProduct.BorderStyle = BorderStyle.FixedSingle;
            picProduct.Location = new Point(100, 155);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(160, 160);
            picProduct.SizeMode = PictureBoxSizeMode.StretchImage;
            picProduct.TabIndex = 9;
            picProduct.TabStop = false;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.Location = new Point(100, 330);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 28);
            btnSave.TabIndex = 10;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.Location = new Point(220, 330);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 28);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // openFileDialogImage
            // 
            openFileDialogImage.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos los archivos|*.*";
            openFileDialogImage.Title = "Seleccionar imagen del producto";
            // 
            // FormProductEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 375);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(picProduct);
            Controls.Add(btnBrowseImage);
            Controls.Add(txtImagePath);
            Controls.Add(lblImagePath);
            Controls.Add(numStock);
            Controls.Add(lblStock);
            Controls.Add(numPrice);
            Controls.Add(lblPrice);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProductEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Producto";
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblStock;
        private NumericUpDown numStock;
        private Label lblImagePath;
        private TextBox txtImagePath;
        private Button btnBrowseImage;
        private PictureBox picProduct;
        private OpenFileDialog openFileDialogImage;
        private Button btnSave;
        private Button btnCancel;
    }
}
