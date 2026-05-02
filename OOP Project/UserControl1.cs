using Guna.UI2.WinForms;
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
    public partial class adddonation2 : UserControl
    {
        public adddonation2()
        {
            InitializeComponent();
        }

        private void adddonation_Load(object sender, EventArgs e)
        {
            ;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void adddonation_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {

        }

        private void phonenumber_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        
        {
            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void save_Click(object sender, EventArgs e)
        {
            // 1. إنشاء كائن جديد من كلاس Donation (تطبيق الـ Class & Object)
            OOP_Project.Donation newDonation = new OOP_Project.Donation();

            newDonation.DonorName = txtDonorName.Text; // اسم المتبرع
                                                       // محاولة تحويل النص لرقم بأمان
            double parsedAmount = 0;
            if (!double.TryParse(txtAmount.Text, out parsedAmount))
            {
                // لو الخانة فاضية أو فيها حروف، هنطلع رسالة ونوقف الحفظ
                MessageBox.Show("من فضلك أدخل المبلغ بشكل صحيح (أرقام فقط)!", "خطأ في الإدخال");
                return; // الـ return دي بتخلي الكود يوقف هنا وميكملش باقي خطوات الحفظ
            }

            // لو الرقم سليم، هنحفظه في الكائن
            newDonation.Amount = parsedAmount;
            newDonation.Date = dtpDate.Value; // التاريخ من الـ DateTimePicker

            // 2. ربط الاختيار بالـ Enum
            newDonation.Category = (OOP_Project.DonationCategory)cmbType.SelectedIndex;

            // 3. إضافة الكائن للمصفوفة (تطبيق Array of Objects)
            OOP_Project.Form1.donationList.Add(newDonation);

            // 4. تحديث الجدول اللي هيظهر في صفحة السجل
            OOP_Project.Form1.dtDonations.Rows.Add(newDonation.DonorName, newDonation.Amount, newDonation.Category, newDonation.Date.ToShortDateString());

            // 5. حفظ في ملف التكست فوراً (تطبيق File Handling)
            OOP_Project.Form1.SaveDataToFile();

            MessageBox.Show("تم حفظ التبرع بنجاح وتسجيله في الملف!");
        }
    }
    }

