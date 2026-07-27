using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnPerson_Click(object sender, EventArgs e)
        {
            PersonForm personForm = new PersonForm();

            personForm.StartPosition = FormStartPosition.Manual;
            personForm.Location = this.Location;
            personForm.Size = this.Size;

            personForm.ShowDialog();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();

            productForm.StartPosition = FormStartPosition.Manual;
            productForm.Location = this.Location;
            productForm.Size = this.Size;

            productForm.ShowDialog();
        }
    }
}
