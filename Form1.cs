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
    public partial class frmWelcome : Form
    {
        public frmWelcome()
        {
            InitializeComponent();
        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Welcome {txtName.Text} to C# programming!", "Welcome",MessageBoxButtons.OKCancel,MessageBoxIcon.Information);
        }
    }
}
