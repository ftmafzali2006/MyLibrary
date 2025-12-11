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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();


            string path = Path.Combine(Application.StartupPath, "users.txt");


            if (!File.Exists(path))
            {
                File.WriteAllText(path, "admin,1234");
            }


            string[] lines = File.ReadAllLines(path);

            bool isValid = false;

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length == 2 &&
                    parts[0] == user &&
                    parts[1] == pass)
                {
                    isValid = true;
                    break;
                }
            }

            if (isValid)
            {
                MessageBox.Show("ورود موفق 🎉");

                panelLogin.Visible = false;
                panelMenu.Visible = true;
            }
            else
            {
                MessageBox.Show("نام کاربری یا رمز اشتباه است ❌");
            }
        }


        private void btnMembers_Click(object sender, EventArgs e)
        {

            panelContent.Controls.Clear();


            MemberForm memberForm = new MemberForm();
            memberForm.TopLevel = false;
            memberForm.FormBorderStyle = FormBorderStyle.None;
            memberForm.Dock = DockStyle.Fill;


            panelContent.Controls.Add(memberForm);
            memberForm.Show();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {

            panelContent.Controls.Clear();


            FormBooks bookForm = new FormBooks();
            bookForm.TopLevel = false;
            bookForm.FormBorderStyle = FormBorderStyle.None;
            bookForm.Dock = DockStyle.Fill;


            panelContent.Controls.Add(bookForm);
            bookForm.Show();

        }

        private void btnSearchBook_Click(object sender, EventArgs e)
        {
            
            panelContent.Controls.Clear();

            SearchForm sf = new SearchForm();
            sf.TopLevel = false;
            sf.FormBorderStyle = FormBorderStyle.None;
            sf.Dock = DockStyle.Fill;

            panelContent.Controls.Add(sf);
            sf.Show();
        }

        

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();

            LoanForm loanForm = new LoanForm();
            loanForm.TopLevel = false;
            loanForm.FormBorderStyle = FormBorderStyle.None;
            loanForm.Dock = DockStyle.Fill;

            panelContent.Controls.Add(loanForm);
            loanForm.Show();
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();

            ReturnForm rf = new ReturnForm();
            rf.TopLevel = false;
            rf.FormBorderStyle = FormBorderStyle.None;
            rf.Dock = DockStyle.Fill;

            panelContent.Controls.Add(rf);
            rf.Show();
        }

    }
}









