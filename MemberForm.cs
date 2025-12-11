using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyLibrary1
{
    public partial class MemberForm : Form
    {
        public MemberForm()
        {
            InitializeComponent();
        }

        private void txtFamily_TextChanged(object sender, EventArgs e)
        {

        }

       
            
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string family = txtFamily.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (name == "" || family == "" || phone == "")
            {
                MessageBox.Show("لطفاً تمام فیلدها را پر کنید");
                return;
            }

            string path = @"C:\Users\karimanstore\Desktop\MyLibrary1\MyLibrary1\members.txt";

            string line = $"{name},{family},{phone}";

            File.AppendAllText(path, line + Environment.NewLine);

            MessageBox.Show("عضو جدید با موفقیت ثبت شد 🎉");

            
            txtName.Text = "";
            txtFamily.Text = "";
            txtPhone.Text = "";
        }


    }
}

