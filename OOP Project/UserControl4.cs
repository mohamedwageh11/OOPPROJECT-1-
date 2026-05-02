using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Project
{
    public partial class reports2 : UserControl
    {
        public reports2()
        {
            InitializeComponent();
        }

        private void gbReports_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            lstReports.Items.Clear(); // نمسح القديم
            double total = 0;

            // العنوان (Header)
            string header = string.Format("{0,-20} | {1,-10} | {2,-15}", "الاسم", "المبلغ", "التاريخ");
            lstReports.Items.Add(header);
            lstReports.Items.Add("------------------------------------------------------------");

            // اللف على مصفوفة الكائنات (Array of Objects)
            // افترضت إن القائمة عندك اسمها allDonations في كلاس الداتا
            foreach (var item in Form1.donationList)
            {
                // هنا بنادي دالة GetSummary اللي موجودة في كلاس Donation 
                // ودي فكرة الـ Polymorphism لو عامل override
                lstReports.Items.Add(item.GetSummary());

                total += item.Amount;
            }

            lblTotal.Text = total.ToString() + " ج.م";
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            // استخدام try-catch (شرط الـ Exception Handling)
            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter("Report.txt"))
                {
                    foreach (var item in lstReports.Items)
                    {
                        file.WriteLine(item.ToString());
                    }
                }
                MessageBox.Show("تم حفظ التقرير في ملف بنجاح!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الحفظ: " + ex.Message);
            }
        }
    }
}
