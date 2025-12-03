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
    public partial class FrmCalc : Form
    {
        public FrmCalc()
        {
            InitializeComponent();
        }

        private void FrmCalc_Load(object sender, EventArgs e)
        {

        }

        private void btnDigit_Click(object sender, EventArgs e)
        {
            Button btn=(Button)sender;  
            textBox1.Text += btn.Text;  
        }
    }
}
