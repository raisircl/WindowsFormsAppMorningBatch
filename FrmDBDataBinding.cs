using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // use to establish the connection with sqlserver

namespace WindowsFormsAppMorningBatch
{
    public partial class FrmDept : Form
    {
        public FrmDept()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=.\sqlexpress;Initial Catalog=MorningDB;Integrated Security=True;TrustServerCertificate=True");
        SqlDataAdapter da = new SqlDataAdapter();
        DataSet ds = new DataSet();
        SqlCommand comm=new SqlCommand();   
        private void FrmDept_Load(object sender, EventArgs e)
        {
            loadGrid(); 
            reset();    
        }
        void loadGrid()
        {
            ds.Tables.Clear();
            comm.CommandText = "select * from tbldept";
            comm.CommandType=CommandType.Text;
            comm.Connection=conn;
            
            da.SelectCommand=comm;  
            da.Fill(ds,"dept");
            dgvDept.DataSource = ds.Tables["dept"];
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            comm.CommandText="insert into tbldept (DName,Loc) values (@dname,@loc)";
            comm.CommandType=CommandType.Text;
            comm.Parameters.AddWithValue("@dname", txtDName.Text);
            comm.Parameters.AddWithValue("@loc", txtLoc.Text);
            conn.Open();
            comm.ExecuteNonQuery();// it is called during insert,update,delete  
            conn.Close();
            comm.Parameters.Clear();
            loadGrid();
            MessageBox.Show("Department saved successfully!");
            reset();    
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            comm.CommandText="update tbldept set DName=@dname, Loc=@loc where DNo=@dno";
            comm.CommandType=CommandType.Text;
            comm.Parameters.AddWithValue("@dname", txtDName.Text);
            comm.Parameters.AddWithValue("@loc", txtLoc.Text);
            comm.Parameters.AddWithValue("@dno", Convert.ToInt32(txtDNo.Text));
            conn.Open();
            comm.ExecuteNonQuery();// it is called during insert,update,delete
            conn.Close();
            comm.Parameters.Clear();
            loadGrid();
            reset();    
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            comm.CommandText="delete from tbldept where DNo=@dno";
            comm.CommandType=CommandType.Text;
            comm.Parameters.AddWithValue("@dno", Convert.ToInt32(txtDNo.Text));
            conn.Open();
            comm.ExecuteNonQuery();// it is called during insert,update,delete
            conn.Close();
            comm.Parameters.Clear();
            loadGrid();
            reset();
        }
        void reset()
        {
            btnDelete.Visible=false;
            btnUpdate.SendToBack(); 
            btnSave.TabStop=true;
            btnUpdate.TabStop=false;    
            txtDNo.Clear();
            txtDName.Clear();
            txtLoc.Clear();
            txtDName.Focus();   
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            reset();    
        }

        private void dgvDept_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDept.Rows[e.RowIndex];
                txtDNo.Text = row.Cells["DNo"].Value.ToString();
                txtDName.Text = row.Cells["DName"].Value.ToString();
                txtLoc.Text = row.Cells["Loc"].Value.ToString();
                txtDName.Focus();   
                btnUpdate.BringToFront();
                btnDelete.Visible=true; 
                btnSave.TabStop=false;
                btnUpdate.TabStop=true;
            }
        }
    }
}
/*
 Assignment:
Create a Windows Forms application to manage employee records with the following features:
1. Add Employee: A form to input employee details (Name, Position, Department, Salary) and save them to a database.
2. View Employees: A DataGridView to display all employee records from the database.
3. Update Employee: Ability to select an employee from the DataGridView, load their details into the form, and update the record in the database.

 */