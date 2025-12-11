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
    public partial class ReturnForm : Form
    {
        public ReturnForm()
        {
            InitializeComponent();
        }

        private void ReturnForm_Load(object sender, EventArgs e)
        {
           
            string membersPath = Path.Combine(Application.StartupPath, "members.txt");
            string booksPath = Path.Combine(Application.StartupPath, "books.txt");
            string loansPath = @"C:\Users\karimanstore\Desktop\MyLibrary1\MyLibrary1\loans.txt";

            
            if (File.Exists(membersPath))
            {
                string[] members = File.ReadAllLines(membersPath);
                foreach (string m in members)
                {
                    string[] p = m.Split(',');
                    if (p.Length >= 2)
                        cmbMember.Items.Add(p[0] + " " + p[1]);
                }
            }

            
            if (File.Exists(booksPath))
            {
                string[] books = File.ReadAllLines(booksPath);
                foreach (string b in books)
                {
                    string[] p = b.Split(',');
                    if (p.Length >= 1)
                    {
                        string bookName = p[0];

                        
                        bool isLoaned = false;
                        if (File.Exists(loansPath))
                        {
                            string[] loans = File.ReadAllLines(loansPath);
                            foreach (string l in loans)
                            {
                                string[] lp = l.Split(',');
                                if (lp.Length >= 2 && lp[1] == bookName)
                                {
                                    isLoaned = true;
                                    break;
                                }
                            }
                        }

                        if (isLoaned)
                            cmbBook.Items.Add(bookName);
                    }
                }
            }
        }

        

        
            private void btnReturn_Click(object sender, EventArgs e)
        {
            if (cmbMember.SelectedIndex == -1 || cmbBook.SelectedIndex == -1)
            {
                MessageBox.Show("لطفاً عضو و کتاب را انتخاب کنید");
                return;
            }

            string selectedMember = cmbMember.SelectedItem.ToString();
            string selectedBook = cmbBook.SelectedItem.ToString();

            string loansPath = @"C:\Users\karimanstore\Desktop\MyLibrary1\MyLibrary1\loans.txt";

            if (!File.Exists(loansPath))
            {
                MessageBox.Show("فایل loans.txt پیدا نشد!");
                return;
            }

            string[] loans = File.ReadAllLines(loansPath);
            List<string> updatedLoans = new List<string>();

            foreach (string l in loans)
            {
                string[] p = l.Split(',');
                if (p.Length >= 4)
                {
                    string member = p[0];
                    string book = p[1];

                    
                    if (book == selectedBook && (member + " " + p[1]) == selectedMember)
                    {
                        continue; 
                    }
                    else
                    {
                        updatedLoans.Add(l);
                    }
                }
            }

            File.WriteAllLines(loansPath, updatedLoans);

            MessageBox.Show("کتاب با موفقیت بازگردانده شد!");

            cmbBook.Items.Remove(selectedBook);
        }

    }
}


