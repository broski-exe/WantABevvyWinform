namespace WantABevvyWinform
{
    partial class BevView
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
            BevGrid = new DataGridView();
            lblBeverages = new Label();
            btnAdd = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)BevGrid).BeginInit();
            SuspendLayout();
            // 
            // BevGrid
            // 
            BevGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BevGrid.Location = new Point(12, 56);
            BevGrid.Name = "BevGrid";
            BevGrid.RowHeadersWidth = 51;
            BevGrid.Size = new Size(776, 253);
            BevGrid.TabIndex = 0;
            // 
            // lblBeverages
            // 
            lblBeverages.AutoSize = true;
            lblBeverages.Font = new Font("Sylfaen", 19.8000011F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBeverages.Location = new Point(284, 9);
            lblBeverages.Name = "lblBeverages";
            lblBeverages.Size = new Size(209, 44);
            lblBeverages.TabIndex = 1;
            lblBeverages.Text = "Beverage List";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(30, 325);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(310, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add Bev to Inventory";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(496, 325);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(254, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete From Inventory";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(361, 379);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh!";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // BevView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lblBeverages);
            Controls.Add(BevGrid);
            Name = "BevView";
            Text = "Form1";
            Load += BevView_Load;
            ((System.ComponentModel.ISupportInitialize)BevGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView BevGrid;
        private Label lblBeverages;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnRefresh;
    }
}
