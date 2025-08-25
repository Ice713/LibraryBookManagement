using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryBookManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDisplayDetails_Click(object sender, EventArgs e)
        {
            Book book = new Book("C# Programming", "Mark Smith", "978-1234567890");

            textBoxAuthor.Text = book.DisplayDetails("author");
            textBoxTitle.Text = book.DisplayDetails("title");
            textBoxISBN.Text = book.DisplayDetails("isbn");
        }
    }
}
