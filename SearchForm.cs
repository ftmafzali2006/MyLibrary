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
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstResults_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
            private void btnSearch_Click(object sender, EventArgs e)
        {
            lstResults.Items.Clear();

            string searchText = txtSearch.Text.Trim().ToLower();
            string booksPath = Path.Combine(Application.StartupPath, "books.txt");
            string loansPath = Path.Combine(Application.StartupPath, "loans.txt");

            if (!File.Exists(booksPath))
            {
                MessageBox.Show("فایل books.txt پیدا نشد!");
                return;
            }

           
            string[] books = File.ReadAllLines(booksPath);
            foreach (string b in books)
            {
                string[] parts = b.Split(',');
                if (parts.Length >= 2)
                {
                    string bookName = parts[0];
                    string author = parts[1];

                    if (bookName.ToLower().Contains(searchText) || author.ToLower().Contains(searchText))
                    {
                        
                        string loanInfo = "";
                        if (File.Exists(loansPath))
                        {
                            string[] loans = File.ReadAllLines(loansPath);
                            foreach (string l in loans)
                            {
                                string[] lParts = l.Split(',');
                                if (lParts.Length >= 4 && lParts[1] == bookName)
                                {
                                    loanInfo = $" - امانت به {lParts[0]} تا {lParts[3]}";
                                }
                            }
                        }

                        lstResults.Items.Add($"{bookName} | {author}{loanInfo}");
                    }
                }
            }

            if (lstResults.Items.Count == 0)
                lstResults.Items.Add("هیچ نتیجه‌ای پیدا نشد");
        }

    }
}

