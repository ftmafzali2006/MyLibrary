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
    public partial class FormBooks : Form
    {
        public FormBooks()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        
            private void btnSaveBook_Click(object sender, EventArgs e)
        {
            string bookName = txtBookName.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string year = txtYear.Text.Trim();

            if (bookName == "" || author == "" || year == "")
            {
                MessageBox.Show("لطفاً همه فیلدها را پر کنید");
                return;
            }

            string path = @"C:\Users\karimanstore\Desktop\MyLibrary1\MyLibrary1\books.txt";

            string line = $"{bookName},{author},{year}";

            File.AppendAllText(path, line + Environment.NewLine);

            MessageBox.Show("کتاب با موفقیت ذخیره شد 🎉");

            
            txtBookName.Text = "";
            txtAuthor.Text = "";
            txtYear.Text = "";
        }

    }
}

