using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppMorningBatch
{
    public partial class FrmControls : Form
    {
        public FrmControls()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (chkStudy.Checked && ChkPlaying.Checked)
            {
                MessageBox.Show("you are excelent student");
            }
            else if (chkStudy.Checked)
            {
                MessageBox.Show("you are better student");
            }
            else if (ChkPlaying.Checked)
            {
                MessageBox.Show("you are  good student");
            }
            else
            {
                MessageBox.Show("you are very bad student");
            }
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            lblSelectedCourses.Text = "Selected Courses:\n";
            foreach (var item in chkbList.CheckedItems)
            {
               lblSelectedCourses .Text += item.ToString() + "\n";   
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(chkbList.Items.Contains(txtNewCourse.Text))
            {
                MessageBox.Show("Course already exists");
                return;
            }   
            chkbList.Items.Add(txtNewCourse.Text); 
        }
    }
}