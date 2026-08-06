using Service;
using Service.Dtos;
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
    public partial class ProductForm : Form
    {
        private readonly ProductApplicationService _productApplicationService;
        private int _selectedProductId;
        public ProductForm()
        {
            InitializeComponent();
            _productApplicationService = new ProductApplicationService();
            btnSave.Click += btnSave_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dgvProduct.CellClick += dgvProduct_CellClick;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();
            btnSave.Enabled =true;
            btnUpdate.Enabled =true;
            btnDelete.Enabled =true;
            btn_Reset.Enabled =true;
            MessageBox.Show("fetching is done!");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var postProductDto = new PostProductDto()
            {
                Title = txtTitle.Text,
                UnitPrice = int.Parse(txtUnitPrice.Text),
                Quantity = int.Parse(txtQuantity.Text),
            };
            _productApplicationService.Post(postProductDto);
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();
            btnUpdate.Enabled =false;
            btnDelete.Enabled =false;
            btn_Reset.Enabled =false;
            MessageBox.Show("saving is done!");

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var updateProductDto = new UpdateProductDto()
            {
                Id = _selectedProductId,
                Title = txtTitle.Text,
                UnitPrice = int.Parse(txtUnitPrice.Text),
                Quantity = int.Parse(txtQuantity.Text),
            };
            _productApplicationService.Update(updateProductDto);
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();
            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            btn_Reset.Enabled = false;
            MessageBox.Show("Updating is done!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Please Select a Product:");
                return;
            }

            var deleteProductDto = new DeleteProductDto
            {
                Id = _selectedProductId
            };

            _productApplicationService.Delete(deleteProductDto);
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
            btn_Reset.Enabled = false;
            MessageBox.Show("Product Deleted Successfully!");


        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedProductId = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells[0].Value);
                txtTitle.Text = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtUnitPrice.Text = dgvProduct.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtQuantity.Text = dgvProduct.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            _productApplicationService.ResetCounter();

            dgvProduct.DataSource = _productApplicationService.GetAllProduct();

            MessageBox.Show("Counter Reseted Successfully!");
        }
    }
}
