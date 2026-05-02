namespace OOP_Project
{
    partial class Form1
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
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.about = new Guna.UI2.WinForms.Guna2Button();
            this.donationhistory = new Guna.UI2.WinForms.Guna2Button();
            this.beneficiaries = new Guna.UI2.WinForms.Guna2Button();
            this.reports = new Guna.UI2.WinForms.Guna2Button();
            this.adddonation = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.welcome = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.White;
            this.guna2Panel1.Controls.Add(this.guna2Panel2);
            this.guna2Panel1.Controls.Add(this.donationhistory);
            this.guna2Panel1.Controls.Add(this.beneficiaries);
            this.guna2Panel1.Controls.Add(this.reports);
            this.guna2Panel1.Controls.Add(this.adddonation);
            this.guna2Panel1.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2Panel1.FillColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.Location = new System.Drawing.Point(750, 0);
            this.guna2Panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(195, 559);
            this.guna2Panel1.TabIndex = 0;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BorderRadius = 20;
            this.guna2Panel2.Controls.Add(this.about);
            this.guna2Panel2.FillColor = System.Drawing.Color.MidnightBlue;
            this.guna2Panel2.Location = new System.Drawing.Point(15, 353);
            this.guna2Panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(160, 55);
            this.guna2Panel2.TabIndex = 5;
            // 
            // about
            // 
            this.about.BackColor = System.Drawing.Color.Transparent;
            this.about.BorderRadius = 20;
            this.about.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.about.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.about.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.about.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.about.FillColor = System.Drawing.Color.Transparent;
            this.about.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.about.ForeColor = System.Drawing.Color.White;
            this.about.HoverState.FillColor = System.Drawing.Color.BlueViolet;
            this.about.HoverState.ForeColor = System.Drawing.Color.White;
            this.about.Location = new System.Drawing.Point(0, 0);
            this.about.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.about.Name = "about";
            this.about.Size = new System.Drawing.Size(161, 55);
            this.about.TabIndex = 4;
            this.about.Text = "About";
            this.about.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // donationhistory
            // 
            this.donationhistory.BorderRadius = 15;
            this.donationhistory.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.donationhistory.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.donationhistory.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.donationhistory.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.donationhistory.FillColor = System.Drawing.Color.Transparent;
            this.donationhistory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.donationhistory.ForeColor = System.Drawing.Color.DimGray;
            this.donationhistory.HoverState.FillColor = System.Drawing.Color.Navy;
            this.donationhistory.HoverState.ForeColor = System.Drawing.Color.White;
            this.donationhistory.Location = new System.Drawing.Point(19, 202);
            this.donationhistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.donationhistory.Name = "donationhistory";
            this.donationhistory.Size = new System.Drawing.Size(157, 34);
            this.donationhistory.TabIndex = 4;
            this.donationhistory.Text = "Donation History";
            this.donationhistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // beneficiaries
            // 
            this.beneficiaries.BorderRadius = 15;
            this.beneficiaries.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.beneficiaries.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.beneficiaries.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.beneficiaries.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.beneficiaries.FillColor = System.Drawing.Color.Transparent;
            this.beneficiaries.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.beneficiaries.ForeColor = System.Drawing.Color.DimGray;
            this.beneficiaries.HoverState.FillColor = System.Drawing.Color.Navy;
            this.beneficiaries.HoverState.ForeColor = System.Drawing.Color.White;
            this.beneficiaries.Location = new System.Drawing.Point(19, 242);
            this.beneficiaries.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.beneficiaries.Name = "beneficiaries";
            this.beneficiaries.Size = new System.Drawing.Size(157, 34);
            this.beneficiaries.TabIndex = 3;
            this.beneficiaries.Text = "Beneficiaries";
            this.beneficiaries.Click += new System.EventHandler(this.btnBeneficiaries_Click);
            // 
            // reports
            // 
            this.reports.BorderRadius = 15;
            this.reports.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.reports.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.reports.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.reports.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.reports.FillColor = System.Drawing.Color.Transparent;
            this.reports.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.reports.ForeColor = System.Drawing.Color.DimGray;
            this.reports.HoverState.FillColor = System.Drawing.Color.Navy;
            this.reports.HoverState.ForeColor = System.Drawing.Color.White;
            this.reports.Location = new System.Drawing.Point(19, 284);
            this.reports.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reports.Name = "reports";
            this.reports.Size = new System.Drawing.Size(157, 34);
            this.reports.TabIndex = 2;
            this.reports.Text = "Reports";
            this.reports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // adddonation
            // 
            this.adddonation.BorderRadius = 15;
            this.adddonation.CheckedState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.adddonation.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.adddonation.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.adddonation.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.adddonation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.adddonation.FillColor = System.Drawing.Color.Transparent;
            this.adddonation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.adddonation.ForeColor = System.Drawing.Color.DimGray;
            this.adddonation.HoverState.FillColor = System.Drawing.Color.Navy;
            this.adddonation.HoverState.ForeColor = System.Drawing.Color.White;
            this.adddonation.Location = new System.Drawing.Point(19, 161);
            this.adddonation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.adddonation.Name = "adddonation";
            this.adddonation.Size = new System.Drawing.Size(157, 34);
            this.adddonation.TabIndex = 1;
            this.adddonation.Text = "Add Donation";
            this.adddonation.Click += new System.EventHandler(this.btnAddDonation_Click);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::OOP_Project.Properties.Resources.FB_IMG_1777142969231;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(35, 12);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(124, 121);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 0;
            this.guna2PictureBox1.TabStop = false;
            // 
            // guna2GradientPanel1
            // 
            this.guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2GradientPanel1.FillColor = System.Drawing.Color.Navy;
            this.guna2GradientPanel1.FillColor2 = System.Drawing.Color.White;
            this.guna2GradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2GradientPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2GradientPanel1.Name = "guna2GradientPanel1";
            this.guna2GradientPanel1.Size = new System.Drawing.Size(750, 34);
            this.guna2GradientPanel1.TabIndex = 4;
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.DarkBlue;
            this.mainPanel.Controls.Add(this.welcome);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 34);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(750, 525);
            this.mainPanel.TabIndex = 5;
            // 
            // welcome
            // 
            this.welcome.BorderRadius = 20;
            this.welcome.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.welcome.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.welcome.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.welcome.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.welcome.FillColor = System.Drawing.Color.Transparent;
            this.welcome.Font = new System.Drawing.Font("Britannic Bold", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcome.ForeColor = System.Drawing.Color.White;
            this.welcome.Location = new System.Drawing.Point(168, 172);
            this.welcome.Name = "welcome";
            this.welcome.Size = new System.Drawing.Size(414, 166);
            this.welcome.TabIndex = 0;
            this.welcome.Text = "WELCOME";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 559);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.guna2GradientPanel1);
            this.Controls.Add(this.guna2Panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "برنامج تبرعات للمحتاجين";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.mainPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button adddonation;
        private Guna.UI2.WinForms.Guna2Button reports;
        private Guna.UI2.WinForms.Guna2Button beneficiaries;
        private Guna.UI2.WinForms.Guna2Button donationhistory;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private Guna.UI2.WinForms.Guna2Button about;
        private System.Windows.Forms.Panel mainPanel;
        private Guna.UI2.WinForms.Guna2Button welcome;
    }
}

