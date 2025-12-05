using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppMorningBatch.Repos.DBRepos;
namespace WindowsFormsAppMorningBatch
{
    public partial class FrmRegions : Form
    {
        StatesDBRepo dBRepo=new StatesDBRepo(); 

        public FrmRegions()
        {
            InitializeComponent();
        }

        private void FrmRegions_Load(object sender, EventArgs e)
        {
            loadStates();   
        }
        void loadStates()
        {
            var states = dBRepo.GetAllStates();
            cmbStates.DataSource = states;
            cmbStates.DisplayMember = "Name";
            cmbStates.ValueMember = "Id";
        }
    }
}
