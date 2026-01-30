namespace WantABevvyWinform
{
    partial class AddBevvy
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
            grpAddBevs = new GroupBox();
            lblRoast = new Label();
            lblBev = new Label();
            comboRoast = new ComboBox();
            comboBean = new ComboBox();
            btnSubmit = new Button();
            txtPrice = new TextBox();
            txtAmount = new TextBox();
            txtWeight = new TextBox();
            txtName = new TextBox();
            txtBrand = new TextBox();
            lblPrice = new Label();
            lblAmount = new Label();
            lblWeight = new Label();
            lblName = new Label();
            lblBrand = new Label();
            grpAddBevs.SuspendLayout();
            SuspendLayout();
            // 
            // grpAddBevs
            // 
            grpAddBevs.Controls.Add(lblRoast);
            grpAddBevs.Controls.Add(lblBev);
            grpAddBevs.Controls.Add(comboRoast);
            grpAddBevs.Controls.Add(comboBean);
            grpAddBevs.Controls.Add(btnSubmit);
            grpAddBevs.Controls.Add(txtPrice);
            grpAddBevs.Controls.Add(txtAmount);
            grpAddBevs.Controls.Add(txtWeight);
            grpAddBevs.Controls.Add(txtName);
            grpAddBevs.Controls.Add(txtBrand);
            grpAddBevs.Controls.Add(lblPrice);
            grpAddBevs.Controls.Add(lblAmount);
            grpAddBevs.Controls.Add(lblWeight);
            grpAddBevs.Controls.Add(lblName);
            grpAddBevs.Controls.Add(lblBrand);
            grpAddBevs.Font = new Font("SimSun-ExtB", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            grpAddBevs.Location = new Point(40, 12);
            grpAddBevs.Name = "grpAddBevs";
            grpAddBevs.Size = new Size(734, 415);
            grpAddBevs.TabIndex = 0;
            grpAddBevs.TabStop = false;
            grpAddBevs.Text = "Add Coffee of Choice";
            // 
            // lblRoast
            // 
            lblRoast.AutoSize = true;
            lblRoast.Location = new Point(80, 290);
            lblRoast.Name = "lblRoast";
            lblRoast.Size = new Size(130, 23);
            lblRoast.TabIndex = 17;
            lblRoast.Text = "Roast Type";
            // 
            // lblBev
            // 
            lblBev.AutoSize = true;
            lblBev.Location = new Point(80, 243);
            lblBev.Name = "lblBev";
            lblBev.Size = new Size(118, 23);
            lblBev.TabIndex = 16;
            lblBev.Text = "Bean Type";
            // 
            // comboRoast
            // 
            comboRoast.FormattingEnabled = true;
            comboRoast.Location = new Point(374, 287);
            comboRoast.Name = "comboRoast";
            comboRoast.Size = new Size(151, 31);
            comboRoast.TabIndex = 15;
            // 
            // comboBean
            // 
            comboBean.FormattingEnabled = true;
            comboBean.Location = new Point(374, 240);
            comboBean.Name = "comboBean";
            comboBean.Size = new Size(151, 31);
            comboBean.TabIndex = 14;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(295, 365);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(94, 29);
            btnSubmit.TabIndex = 13;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(374, 197);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 30);
            txtPrice.TabIndex = 11;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(374, 157);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 30);
            txtAmount.TabIndex = 10;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(374, 116);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(125, 30);
            txtWeight.TabIndex = 9;
            // 
            // txtName
            // 
            txtName.Location = new Point(528, 73);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 30);
            txtName.TabIndex = 8;
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(518, 37);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(125, 30);
            txtBrand.TabIndex = 7;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(102, 197);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(70, 23);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "Price";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(101, 157);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(82, 23);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "Amount";
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(92, 116);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(238, 23);
            lblWeight.TabIndex = 3;
            lblWeight.Text = "Weight ( in ounces)";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(101, 73);
            lblName.Name = "lblName";
            lblName.Size = new Size(58, 23);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(101, 37);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(70, 23);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "Brand";
            // 
            // AddBevvy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpAddBevs);
            Name = "AddBevvy";
            Text = "AddBevvy";
            Load += AddBevvy_Load;
            grpAddBevs.ResumeLayout(false);
            grpAddBevs.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpAddBevs;
        private TextBox txtPrice;
        private TextBox txtAmount;
        private TextBox txtWeight;
        private TextBox txtName;
        private TextBox txtBrand;
        private Label lblPrice;
        private Label lblAmount;
        private Label lblWeight;
        private Label lblName;
        private Label lblBrand;
        private Button btnSubmit;
        private Label lblRoast;
        private Label lblBev;
        private ComboBox comboRoast;
        private ComboBox comboBean;
    }
}