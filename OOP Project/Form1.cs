using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace OOP_Project
{
    // الكلاس الأساسي للفورم لازم يكون أول واحد عشان الديزاين يشتغل
    public partial class Form1 : Form
    {
        public static List<Donation> donationList = new List<Donation>();
        public static System.Data.DataTable dtDonations = new System.Data.DataTable();

        adddonation2 ucAdd = new adddonation2();
        donationhistory2 ucHistory = new donationhistory2();
        beneficiaries2 ucBen = new beneficiaries2();
        reports2 ucRep = new reports2();
        about2 ucAb = new about2();

        public Form1()
        {
            InitializeComponent();
            SetupDataTable();
            LoadDataFromFile();
        }

        private void SetupDataTable()
        {
            if (dtDonations.Columns.Count == 0)
            {
                dtDonations.Columns.Add("اسم المتبرع");
                dtDonations.Columns.Add("المبلغ");
                dtDonations.Columns.Add("نوع التبرع");
                dtDonations.Columns.Add("التاريخ");
            }
        }

        public static void SaveDataToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("donations.txt"))
                {
                    foreach (var d in donationList)
                    {
                        sw.WriteLine($"{d.DonorName}|{d.Amount}|{d.Category}|{d.Date}");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error saving: " + ex.Message); }
        }

        private void LoadDataFromFile()
        {
            try
            {
                if (File.Exists("donations.txt"))
                {
                    string[] lines = File.ReadAllLines("donations.txt");
                    foreach (string line in lines)
                    {
                        string[] data = line.Split('|');
                        Donation d = new Donation
                        {
                            DonorName = data[0],
                            Amount = double.Parse(data[1]),
                            Category = (DonationCategory)Enum.Parse(typeof(DonationCategory), data[2]),
                            Date = DateTime.Parse(data[3])
                        };
                        donationList.Add(d);
                        dtDonations.Rows.Add(d.DonorName, d.Amount, d.Category, d.Date.ToShortDateString());
                    }
                }
            }
            catch { }
        }

        private void addUserControl(UserControl usercontrol)
        {
            mainPanel.Controls.Clear();
            usercontrol.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(usercontrol);
            usercontrol.BringToFront();
        }

        private void btnAddDonation_Click(object sender, EventArgs e) => addUserControl(new adddonation2());
        private void btnHistory_Click(object sender, EventArgs e) => addUserControl(ucHistory);
        private void btnBeneficiaries_Click(object sender, EventArgs e) => addUserControl(ucBen);
        private void btnReports_Click(object sender, EventArgs e) => addUserControl(ucRep);
        private void btnAbout_Click(object sender, EventArgs e) => addUserControl(ucAb);

        private void Form1_Load(object sender, EventArgs e) { }
    }

    // --- الشغل بتاع الـ OOP نزله تحت هنا عشان الديزاين يشتغل ---

    public enum DonationCategory { Money, Food, Clothes, Other }

    public class BaseEntity
    {
        public DateTime Date { get; set; }
        public virtual string GetSummary() => $"التاريخ: {Date.ToShortDateString()}";
    }

    public class Donation : BaseEntity
    {
        public string DonorName { get; set; }
        public double Amount { get; set; }
        public DonationCategory Category { get; set; }
        public override string GetSummary() => $"{DonorName} تبرع بـ {Amount}";
    }
}