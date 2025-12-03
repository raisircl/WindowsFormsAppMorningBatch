using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppMorningBatch.Repos.Interfaces;
using WindowsFormsAppMorningBatch.Repos;
using WindowsFormsAppMorningBatch.Models;
namespace WindowsFormsAppMorningBatch
{
    public partial class FrmDataBinding : Form
    {
        private IStateRepo _stateRepo; 
        private IDistrictRepo _districtRepo;
        bool isStateLoaded = false;
        bool isdistrictLoaded = false;  
        bool isCityLoaded = false;  

        public FrmDataBinding()
        { 
            _stateRepo = new StateRepo();
            _districtRepo = new DistrictRepo();
            InitializeComponent();
        }

        private void FrmDataBinding_Load(object sender, EventArgs e)
        {
            
            List<State> states = _stateRepo.GetAllStates();
            
            cmbStates.DataSource = states;
            cmbStates.DisplayMember = "Name";
            cmbStates.ValueMember = "Id";
            if(states.Count > 0)
            {
                cmbStates.SelectedIndex = 0;
            }
            isStateLoaded = true;
            if(isStateLoaded)
            {                 
                LoadDistricts();
            }
            
        }
        void LoadDistricts()
        {
            List<District> districts = _districtRepo.GetDistrictsByStateId(Convert.ToInt32(cmbStates.SelectedValue));

            cmbDistricts.DataSource = districts;
            cmbDistricts.DisplayMember = "Name";
            cmbDistricts.ValueMember = "Id";
            if(districts.Count > 0)
            {
                cmbDistricts.SelectedIndex = 0;
            }
            isdistrictLoaded = true;
            if(isdistrictLoaded)
            {
                LoadCities(Convert.ToInt32(cmbDistricts.SelectedValue));
            }
        }
        void LoadCities( int did)
        {
            List<City> cities = new CityRepo().GetCitiesByDistrictId(did);
            cmbCities.DataSource = cities;
            cmbCities.DisplayMember = "Name";
            cmbCities.ValueMember = "Id";
        }
        private void cmbStates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isStateLoaded)
            {
                LoadDistricts();
            }
        }

        private void cmbDistricts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isdistrictLoaded)
            {
                LoadCities(Convert.ToInt32(cmbDistricts.SelectedValue));
            }
        }
    }
}
