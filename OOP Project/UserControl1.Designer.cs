namespace OOP_Project
{
    partial class adddonation2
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
            this.txtDonorName = new Guna.UI2.WinForms.Guna2TextBox();
            this.donorname = new Guna.UI2.WinForms.Guna2Button();
            this.phonenumber = new Guna.UI2.WinForms.Guna2Button();
            this.donationtype = new Guna.UI2.WinForms.Guna2Button();
            this.amount = new Guna.UI2.WinForms.Guna2Button();
            this.date = new Guna.UI2.WinForms.Guna2Button();
            this.notes = new Guna.UI2.WinForms.Guna2Button();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNotes = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.dtpDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.guna2Panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtDonorName
            // 
            this.txtDonorName.BorderRadius = 20;
            this.txtDonorName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDonorName.DefaultText = "";
            this.txtDonorName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDonorName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDonorName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDonorName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDonorName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDonorName.FocusedState.FillColor = System.Drawing.Color.Lavender;
            this.txtDonorName.Font = new System.Drawing.Font("Arial", 10.2F);
            this.txtDonorName.ForeColor = System.Drawing.Color.Black;
            this.txtDonorName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDonorName.Location = new System.Drawing.Point(182, 73);
            this.txtDonorName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDonorName.Name = "txtDonorName";
            this.txtDonorName.PlaceholderText = "اكتب اسمك هنا";
            this.txtDonorName.SelectedText = "";
            this.txtDonorName.Size = new System.Drawing.Size(294, 45);
            this.txtDonorName.TabIndex = 0;
            this.txtDonorName.TextChanged += new System.EventHandler(this.guna2TextBox1_TextChanged);
            // 
            // donorname
            // 
            this.donorname.CheckedState.BorderColor = System.Drawing.Color.Transparent;
            this.donorname.CheckedState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.donorname.CheckedState.ForeColor = System.Drawing.Color.Transparent;
            this.donorname.DisabledState.BorderColor = System.Drawing.Color.Transparent;
            this.donorname.DisabledState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.donorname.DisabledState.FillColor = System.Drawing.Color.Transparent;
            this.donorname.DisabledState.ForeColor = System.Drawing.Color.Transparent;
            this.donorname.FillColor = System.Drawing.Color.Transparent;
            this.donorname.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.donorname.ForeColor = System.Drawing.Color.Black;
            this.donorname.Location = new System.Drawing.Point(34, 73);
            this.donorname.Name = "donorname";
            this.donorname.Size = new System.Drawing.Size(142, 45);
            this.donorname.TabIndex = 1;
            this.donorname.Text = "Donor Name";
            // 
            // phonenumber
            // 
            this.phonenumber.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.phonenumber.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.phonenumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.phonenumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.phonenumber.FillColor = System.Drawing.Color.Transparent;
            this.phonenumber.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phonenumber.ForeColor = System.Drawing.Color.Black;
            this.phonenumber.Location = new System.Drawing.Point(34, 124);
            this.phonenumber.Name = "phonenumber";
            this.phonenumber.Size = new System.Drawing.Size(142, 45);
            this.phonenumber.TabIndex = 2;
            this.phonenumber.Text = "Phone Number";
            this.phonenumber.Click += new System.EventHandler(this.phonenumber_Click);
            // 
            // donationtype
            // 
            this.donationtype.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.donationtype.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.donationtype.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.donationtype.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.donationtype.FillColor = System.Drawing.Color.Transparent;
            this.donationtype.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.donationtype.ForeColor = System.Drawing.Color.Black;
            this.donationtype.Location = new System.Drawing.Point(34, 175);
            this.donationtype.Name = "donationtype";
            this.donationtype.Size = new System.Drawing.Size(142, 45);
            this.donationtype.TabIndex = 3;
            this.donationtype.Text = "Donation Type";
            // 
            // amount
            // 
            this.amount.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.amount.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.amount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.amount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.amount.FillColor = System.Drawing.Color.Transparent;
            this.amount.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amount.ForeColor = System.Drawing.Color.Black;
            this.amount.Location = new System.Drawing.Point(20, 226);
            this.amount.Name = "amount";
            this.amount.Size = new System.Drawing.Size(156, 45);
            this.amount.TabIndex = 4;
            this.amount.Text = "Amount/Quantity";
            // 
            // date
            // 
            this.date.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.date.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.date.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.date.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.date.FillColor = System.Drawing.Color.Transparent;
            this.date.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.date.ForeColor = System.Drawing.Color.Black;
            this.date.Location = new System.Drawing.Point(34, 277);
            this.date.Name = "date";
            this.date.Size = new System.Drawing.Size(142, 45);
            this.date.TabIndex = 5;
            this.date.Text = "Date";
            this.date.Click += new System.EventHandler(this.guna2Button4_Click);
            // 
            // notes
            // 
            this.notes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.notes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.notes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.notes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.notes.FillColor = System.Drawing.Color.Transparent;
            this.notes.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notes.ForeColor = System.Drawing.Color.Black;
            this.notes.Location = new System.Drawing.Point(34, 328);
            this.notes.Name = "notes";
            this.notes.Size = new System.Drawing.Size(142, 45);
            this.notes.TabIndex = 6;
            this.notes.Text = "Notes";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderRadius = 20;
            this.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhone.DefaultText = "";
            this.txtPhone.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPhone.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPhone.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhone.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhone.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhone.FocusedState.FillColor = System.Drawing.Color.Lavender;
            this.txtPhone.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.ForeColor = System.Drawing.Color.Black;
            this.txtPhone.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhone.Location = new System.Drawing.Point(182, 126);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderText = "اكتب رقمك هنا";
            this.txtPhone.SelectedText = "";
            this.txtPhone.Size = new System.Drawing.Size(294, 45);
            this.txtPhone.TabIndex = 7;
            // 
            // txtAmount
            // 
            this.txtAmount.BorderRadius = 20;
            this.txtAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAmount.DefaultText = "";
            this.txtAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAmount.FocusedState.FillColor = System.Drawing.Color.Lavender;
            this.txtAmount.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.ForeColor = System.Drawing.Color.Black;
            this.txtAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAmount.Location = new System.Drawing.Point(182, 232);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.PlaceholderText = "اكتب الكمية أو العدد التي تم التبرع بها";
            this.txtAmount.SelectedText = "";
            this.txtAmount.Size = new System.Drawing.Size(294, 45);
            this.txtAmount.TabIndex = 9;
            // 
            // txtNotes
            // 
            this.txtNotes.BorderRadius = 20;
            this.txtNotes.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNotes.DefaultText = "";
            this.txtNotes.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNotes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNotes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNotes.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNotes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNotes.FocusedState.FillColor = System.Drawing.Color.Lavender;
            this.txtNotes.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNotes.ForeColor = System.Drawing.Color.Black;
            this.txtNotes.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNotes.Location = new System.Drawing.Point(182, 338);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.PlaceholderText = "ملاحظات";
            this.txtNotes.SelectedText = "";
            this.txtNotes.Size = new System.Drawing.Size(294, 114);
            this.txtNotes.TabIndex = 11;
            // 
            // cmbType
            // 
            this.cmbType.BackColor = System.Drawing.Color.Transparent;
            this.cmbType.BorderRadius = 20;
            this.cmbType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.cmbType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbType.ItemHeight = 30;
            this.cmbType.Items.AddRange(new object[] {
            "Money",
            "Food",
            "Clothes",
            "Others"});
            this.cmbType.Location = new System.Drawing.Point(182, 184);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(294, 36);
            this.cmbType.TabIndex = 12;
            this.cmbType.SelectedIndexChanged += new System.EventHandler(this.guna2ComboBox1_SelectedIndexChanged);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BorderRadius = 20;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.FillColor = System.Drawing.Color.Transparent;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.BlueViolet;
            this.btnSave.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(0, 0);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 42);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.save_Click);
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BorderRadius = 20;
            this.guna2Panel2.Controls.Add(this.btnSave);
            this.guna2Panel2.FillColor = System.Drawing.Color.MidnightBlue;
            this.guna2Panel2.Location = new System.Drawing.Point(600, 446);
            this.guna2Panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(100, 42);
            this.guna2Panel2.TabIndex = 15;
            // 
            // dtpDate
            // 
            this.dtpDate.BorderRadius = 20;
            this.dtpDate.Checked = true;
            this.dtpDate.FillColor = System.Drawing.Color.White;
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDate.Location = new System.Drawing.Point(182, 286);
            this.dtpDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(294, 36);
            this.dtpDate.TabIndex = 16;
            this.dtpDate.Value = new System.DateTime(2026, 4, 30, 3, 29, 45, 827);
            // 
            // adddonation2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.notes);
            this.Controls.Add(this.date);
            this.Controls.Add(this.amount);
            this.Controls.Add(this.donationtype);
            this.Controls.Add(this.phonenumber);
            this.Controls.Add(this.donorname);
            this.Controls.Add(this.txtDonorName);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "adddonation2";
            this.Size = new System.Drawing.Size(750, 525);
            this.Load += new System.EventHandler(this.adddonation_Load);
            this.guna2Panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtDonorName;
        private Guna.UI2.WinForms.Guna2Button donorname;
        private Guna.UI2.WinForms.Guna2Button phonenumber;
        private Guna.UI2.WinForms.Guna2Button donationtype;
        private Guna.UI2.WinForms.Guna2Button amount;
        private Guna.UI2.WinForms.Guna2Button date;
        private Guna.UI2.WinForms.Guna2Button notes;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtAmount;
        private Guna.UI2.WinForms.Guna2TextBox txtNotes;
        private Guna.UI2.WinForms.Guna2ComboBox cmbType;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDate;
    }
}
