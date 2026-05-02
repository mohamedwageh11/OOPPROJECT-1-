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
    public partial class about2 : UserControl
    {
        public about2()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://wa.me/201234567890");
        }

        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {
            // الرابط الرسمي لكلية الحاسبات والمعلومات جامعة المنصورة
            string url = "https://csifac.mans.edu.eg/";

            try
            {
                // الكود اللي بيفتح المتصفح ويروح للرابط
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // ضرورية عشان يفتح المتصفح الافتراضي للجهاز
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("عفواً، لا يمكن فتح الموقع حالياً: " + ex.Message);
            }
        }
    }
}