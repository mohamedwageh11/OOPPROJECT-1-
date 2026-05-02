namespace OOP_Project
{
    partial class reports2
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbReports = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lstReports = new System.Windows.Forms.ListBox();
            this.btnGenerate = new Guna.UI2.WinForms.Guna2Button();
            this.btnSaveFile = new Guna.UI2.WinForms.Guna2Button();
            this.btnFilter = new Guna.UI2.WinForms.Guna2Button();
            this.cmbTypeFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            this.gbReports.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbReports
            // 
            this.gbReports.Controls.Add(this.lblTotal);
            this.gbReports.Controls.Add(this.label1);
            this.gbReports.Controls.Add(this.lstReports);
            this.gbReports.Controls.Add(this.btnGenerate);
            this.gbReports.Controls.Add(this.btnSaveFile);
            this.gbReports.Controls.Add(this.btnFilter);
            this.gbReports.Controls.Add(this.cmbTypeFilter);
            this.gbReports.FillColor = System.Drawing.Color.Transparent;
            this.gbReports.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.gbReports.ForeColor = System.Drawing.Color.Black;
            this.gbReports.Location = new System.Drawing.Point(0, 0);
            this.gbReports.Name = "gbReports";
            this.gbReports.Size = new System.Drawing.Size(750, 525);
            this.gbReports.TabIndex = 0;
            this.gbReports.Text = "نظام التقارير والإحصائيات";
            this.gbReports.Click += new System.EventHandler(this.gbReports_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Black;
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(579, 345);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(0, 20);
            this.lblTotal.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(575, 319);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "إجمالي المبالغ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lstReports
            // 
            this.lstReports.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstReports.FormattingEnabled = true;
            this.lstReports.ItemHeight = 17;
            this.lstReports.Location = new System.Drawing.Point(26, 235);
            this.lstReports.Name = "lstReports";
            this.lstReports.Size = new System.Drawing.Size(414, 242);
            this.lstReports.TabIndex = 4;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BorderRadius = 15;
            this.btnGenerate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGenerate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGenerate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGenerate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGenerate.FillColor = System.Drawing.Color.Navy;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(22, 149);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(180, 36);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "توليد تقرير كامل";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.BorderRadius = 15;
            this.btnSaveFile.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveFile.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveFile.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveFile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveFile.FillColor = System.Drawing.Color.Navy;
            this.btnSaveFile.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSaveFile.ForeColor = System.Drawing.Color.White;
            this.btnSaveFile.Location = new System.Drawing.Point(256, 149);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(180, 36);
            this.btnSaveFile.TabIndex = 2;
            this.btnSaveFile.Text = "حفظ التقرير";
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // btnFilter
            // 
            this.btnFilter.BorderRadius = 15;
            this.btnFilter.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFilter.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFilter.FillColor = System.Drawing.Color.Navy;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(256, 77);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(180, 36);
            this.btnFilter.TabIndex = 1;
            this.btnFilter.Text = "تصفية";
            // 
            // cmbTypeFilter
            // 
            this.cmbTypeFilter.BackColor = System.Drawing.Color.Transparent;
            this.cmbTypeFilter.BorderRadius = 15;
            this.cmbTypeFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeFilter.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTypeFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTypeFilter.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTypeFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbTypeFilter.ItemHeight = 30;
            this.cmbTypeFilter.Items.AddRange(new object[] {
            "Money",
            "Food",
            "Clothes",
            "Others"});
            this.cmbTypeFilter.Location = new System.Drawing.Point(22, 77);
            this.cmbTypeFilter.Name = "cmbTypeFilter";
            this.cmbTypeFilter.Size = new System.Drawing.Size(180, 36);
            this.cmbTypeFilter.TabIndex = 0;
            // 
            // reports2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.Controls.Add(this.gbReports);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "reports2";
            this.Size = new System.Drawing.Size(750, 525);
            this.gbReports.ResumeLayout(false);
            this.gbReports.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox gbReports;
        private Guna.UI2.WinForms.Guna2ComboBox cmbTypeFilter;
        private Guna.UI2.WinForms.Guna2Button btnGenerate;
        private Guna.UI2.WinForms.Guna2Button btnSaveFile;
        private Guna.UI2.WinForms.Guna2Button btnFilter;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstReports;
    }
}
