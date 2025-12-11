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
    public partial class LoanForm : Form
    {
        public LoanForm()
        {
            InitializeComponent();
        }

     
            private void LoanForm_Load(object sender, EventArgs e)
        {
            // پر کردن اعضا
            string membersPath = Path.Combine(Application.StartupPath, "members.txt");
            if (File.Exists(membersPath))
            {
                string[] members = File.ReadAllLines(membersPath);
                foreach (string m in members)
                {
                    string[] parts = m.Split(',');
                    if (parts.Length >= 2)
                        cmbMembers.Items.Add(parts[0] + " " + parts[1]);
                }
            }

            
            string booksPath = Path.Combine(Application.StartupPath, "books.txt");
            if (File.Exists(booksPath))
            {
                string[] books = File.ReadAllLines(booksPath);
                foreach (string b in books)
                {
                    string[] parts = b.Split(',');
                    if (parts.Length >= 1)
                        cmbBooks.Items.Add(parts[0]);
                }
            }
        }

       
            private void btnSaveLoan_Click(object sender, EventArgs e)
        {
            if (cmbMembers.SelectedIndex == -1 || cmbBooks.SelectedIndex == -1)
            {
                MessageBox.Show("لطفاً عضو و کتاب را انتخاب کنید");
                return;
            }

            string member = cmbMembers.SelectedItem.ToString();
            string book = cmbBooks.SelectedItem.ToString();
            string loanDate = dtpLoanDate.Value.ToShortDateString();
            string returnDate = dtpReturnDate.Value.ToShortDateString();

            string path = @"C:\Users\karimanstore\Desktop\MyLibrary1\MyLibrary1\loans.txt";

            string line = $"{member},{book},{loanDate},{returnDate}";

            File.AppendAllText(path, line + Environment.NewLine);

            MessageBox.Show("امانت ثبت شد 🎉");

            
            cmbMembers.SelectedIndex = -1;
            cmbBooks.SelectedIndex = -1;
        }

    }
}


