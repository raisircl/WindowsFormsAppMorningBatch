using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppMorningBatch.Models;
using WindowsFormsAppMorningBatch.Repos.DBRepos;

namespace WindowsFormsAppMorningBatch
{
    public partial class FrmStates : Form
    {
        StatesDBRepo dBRepo = new StatesDBRepo();
        public FrmStates()
        {
            InitializeComponent();
        }

        private void FrmStates_Load(object sender, EventArgs e)
        {
            loadStates();   
            reset();   
        }
        void loadStates()
        {
            if (dBRepo != null) {
                var states = dBRepo.GetAllStates();
                dgvStates.DataSource = states;
            }
            //code to load states in datagridview
        }   
        void reset()
        {
            btnUpdate.SendToBack();
            btnDelete.Visible = false;  
            txtStateName.Focus();   
            txtStateId.Clear();
            txtStateName.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            State state = new State
            {
                Name = txtStateName.Text
            };  
            dBRepo.SaveState(state);
            loadStates();
            reset();
        }

        private void dgvStates_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDelete.Visible = true;   
            btnUpdate.BringToFront();   
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStates.Rows[e.RowIndex];
                txtStateId.Text = row.Cells["Id"].Value.ToString();
                txtStateName.Text = row.Cells["Name"].Value.ToString();
                txtStateName.Focus();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           State state = new State
            {
                Id = Convert.ToInt32( txtStateId.Text),
                Name = txtStateName.Text
            };
            dBRepo.UpdateState(state);
            loadStates();
            reset();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            dBRepo.DeleteState(Convert.ToInt32( txtStateId.Text));
            loadStates();
            reset();    
        }
    }
}
