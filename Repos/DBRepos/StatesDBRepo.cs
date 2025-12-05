using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppMorningBatch.Models;
using WindowsFormsAppMorningBatch.Repos.Interfaces;
using System.Data.SqlClient;
using System.Data;  
namespace WindowsFormsAppMorningBatch.Repos.DBRepos
{
    public class StatesDBRepo : IStateRepo
    {
        SqlConnection conn;
        SqlCommand comm=new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();   
         
        public StatesDBRepo()
        {
            conn = new SqlConnection();
            conn.ConnectionString = @"Data Source=.\sqlexpress;Initial Catalog=MorningDB;Integrated Security=True;TrustServerCertificate=True";
        }
       
        public void DeleteState(int id)
        {
            comm.CommandText = "delete from States where Id=@id";
            comm.CommandType = CommandType.Text;
            comm.Parameters.AddWithValue("@id", id);
            comm.Connection = conn;
            conn.Open();
            comm.ExecuteNonQuery();
            conn.Close();
            comm.Parameters.Clear();
        }

        public List<State> GetAllStates()
        {
            comm.CommandText = "select * from States";
            comm.CommandType = CommandType.Text; // text, stored procedure, table direct
            comm.Connection = conn; 

            DataTable dt = new DataTable();
            da.SelectCommand = comm;
            da.Fill(dt);
            
            //List<State> states = new List<State>();
            //foreach (DataRow row in dt.Rows)
            //{
            //    states.Add(new State
            //    {

            //        Id = (int)row["Id"],
            //        Name = row["Name"].ToString()
            //    });
            //}
            //linq version
            var states = (from DataRow row in dt.Rows
                              select new State
                              {
                                  Id = (int)row["Id"],
                                  Name = row["Name"].ToString()
                              }).ToList();
            return states;
        }

        public State GetStateById(int id)
        {
          comm.CommandText = "select * from States where Id=@id";
            comm.CommandType = CommandType.Text;
            comm.Parameters.AddWithValue("@id", id);
            comm.Connection = conn; 
            DataTable dt = new DataTable();
            da.SelectCommand = comm;
            da.Fill(dt);
            comm.Parameters.Clear();
            //if (dt.Rows.Count > 0)
            //{
            //    DataRow row = dt.Rows[0];
            //    State state = new State
            //    {
            //        Id = (int)row["Id"],
            //        Name = row["Name"].ToString()
            //    };
            //    return state;
            //}
            //else
            //{
            //    return null;
            //}
            //linq version  
            var state = (from DataRow row in dt.Rows
                             select new State
                             {
                                 Id = (int)row["Id"],
                                 Name = row["Name"].ToString()
                             }).FirstOrDefault(); 
            return state;   
        }

        public void SaveState(State state)
        {
            comm.CommandText = "insert into States (Name) values (@name)";
            comm.CommandType = CommandType.Text;
            comm.Parameters.AddWithValue("@name", state.Name);
            comm.Connection = conn; 
            conn.Open();
            comm.ExecuteNonQuery();
            conn.Close();
            comm.Parameters.Clear();
        }

        public void UpdateState(State state)
        {
            comm.CommandText= "update States set Name=@name where Id=@id";  
            comm.CommandType=CommandType.Text;
            comm.Parameters.AddWithValue("@name", state.Name);
            comm.Parameters.AddWithValue("@id", state.Id);
            comm.Connection=conn;
            conn.Open();
            comm.ExecuteNonQuery();
            conn.Close();
            comm.Parameters.Clear();
        }
    }
}
