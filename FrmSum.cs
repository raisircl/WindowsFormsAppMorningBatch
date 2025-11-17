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
    public partial class FrmSum : Form
    {
        public FrmSum()
        {
            InitializeComponent();
        }

       

        private void btnOps_Click(object sender, EventArgs e)
        {
            int n1, n2;
            Button btn=(Button)sender;
            
            string op=btn.Text;

            
            n1 = Convert.ToInt32(txtN1.Text);
            n2 = Convert.ToInt32(txtN2.Text);

            if(op=="+")
                lblResult.Text = Convert.ToString(n1 + n2);
            else if(op=="-")
                lblResult.Text = Convert.ToString(n1 - n2);
            else if(op=="*")
                lblResult.Text = Convert.ToString(n1 * n2);
            
        }
    }
}
