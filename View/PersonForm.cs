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
    public partial class PersonForm : Form
    {
        private readonly PersonApplicationService _personApplicationService;
        public int _selectedPersonId;
        public PersonForm()
        {
            InitializeComponent();
            _personApplicationService = new PersonApplicationService();
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvPerson.DataSource = _personApplicationService.GetAllPerson();
            btnSave.Enabled = true;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            btn_Reset.Enabled = true;
            MessageBox.Show("fetching is done!");
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            var postPersonDto = new PostPersonDto()
            {
                FirstName = txtFName.Text,
                LastName = txtLName.Text,
            };
            _personApplicationService.Post(postPersonDto);
            dgvPerson.DataSource = _personApplicationService.GetAllPerson();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btn_Reset.Enabled = false;
            MessageBox.Show("saving is done!");

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var updatePersonDto = new UpdatePersonDto()
            {
                Id = _selectedPersonId,
                FirstName = txtFName.Text,
                LastName = txtLName.Text,

            };
            _personApplicationService.Update(updatePersonDto);
            dgvPerson.DataSource = _personApplicationService.GetAllPerson();
            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            btn_Reset.Enabled = false;
            MessageBox.Show("Updating is done!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedPersonId <= 0)
            {
                MessageBox.Show("Please Select a Person:");
                return;
            }

            var deletePersonDto = new DeletePersonDto
            {
                Id = _selectedPersonId
            };

            _personApplicationService.Delete(deletePersonDto);
            dgvPerson.DataSource = _personApplicationService.GetAllPerson();
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
            btn_Reset.Enabled = false;
            MessageBox.Show("Person Deleted Successfully!");


        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPerson_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedPersonId = Convert.ToInt32(dgvPerson.Rows[e.RowIndex].Cells[0].Value);
                txtFName.Text = dgvPerson.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtLName.Text = dgvPerson.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            _personApplicationService.ResetCounter();

            dgvPerson.DataSource = _personApplicationService.GetAllPerson();

            MessageBox.Show("Counter Reseted Successfully!");
        }
    }
}
