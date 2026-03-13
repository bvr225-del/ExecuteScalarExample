using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;//import the namespace

namespace ExecuteScalarExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* create reference variables */
            //SqlConnection cn;
            //SqlCommand cmd;

            /* create objects */
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();

            /* call properties */
            cn.ConnectionString = "data source=DESKTOP-S8CP3CH; integrated security=yes; initial catalog=SQLPRACTICE123";
            cmd.CommandText = "select EmpName from Employee where EmpID=2";
            cmd.Connection = cn;

            /* call methods */
            cn.Open();
            object obj = cmd.ExecuteScalar();
            cn.Close();
            string n = Convert.ToString(obj);
            string msg = "Emp Name: " + n;
            Console.WriteLine(msg);
            Console.ReadKey();
        }
    }
}
