namespace SmartMartProject
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnViewPurchases = new Button();
            btnNoPurchases = new Button();
            btnSalesPerCustomer = new Button();
            btnSalesPerCategory = new Button();
            dgvResults = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // btnViewPurchases
            // 
            btnViewPurchases.Location = new Point(65, 20);
            btnViewPurchases.Name = "btnViewPurchases";
            btnViewPurchases.Size = new Size(112, 34);
            btnViewPurchases.TabIndex = 0;
            btnViewPurchases.Text = "ViewPurchases";
            btnViewPurchases.UseVisualStyleBackColor = true;
            btnViewPurchases.Click += btnViewPurchases_Click;
            // 
            // btnNoPurchases
            // 
            btnNoPurchases.Location = new Point(67, 88);
            btnNoPurchases.Name = "btnNoPurchases";
            btnNoPurchases.Size = new Size(112, 34);
            btnNoPurchases.TabIndex = 1;
            btnNoPurchases.Text = "Purchases";
            btnNoPurchases.UseVisualStyleBackColor = true;
            btnNoPurchases.Click += btnNoPurchases_Click;
            // 
            // btnSalesPerCustomer
            // 
            btnSalesPerCustomer.Location = new Point(68, 149);
            btnSalesPerCustomer.Name = "btnSalesPerCustomer";
            btnSalesPerCustomer.Size = new Size(112, 34);
            btnSalesPerCustomer.TabIndex = 2;
            btnSalesPerCustomer.Text = "salesPcustomer";
            btnSalesPerCustomer.UseVisualStyleBackColor = true;
            btnSalesPerCustomer.Click += btnSalesPerCustomer_Click;
            // 
            // btnSalesPerCategory
            // 
            btnSalesPerCategory.Location = new Point(72, 221);
            btnSalesPerCategory.Name = "btnSalesPerCategory";
            btnSalesPerCategory.Size = new Size(112, 34);
            btnSalesPerCategory.TabIndex = 3;
            btnSalesPerCategory.Text = "SalesPcategory";
            btnSalesPerCategory.UseVisualStyleBackColor = true;
            btnSalesPerCategory.Click += btnSalesPerCategory_Click;
            // 
            // dgvResults
            // 
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(407, 50);
            dgvResults.Name = "dgvResults";
            dgvResults.RowHeadersWidth = 62;
            dgvResults.Size = new Size(360, 225);
            dgvResults.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvResults);
            Controls.Add(btnSalesPerCategory);
            Controls.Add(btnSalesPerCustomer);
            Controls.Add(btnNoPurchases);
            Controls.Add(btnViewPurchases);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnViewPurchases;
        private Button btnNoPurchases;
        private Button btnSalesPerCustomer;
        private Button btnSalesPerCategory;
        private DataGridView dgvResults;
    }
}
