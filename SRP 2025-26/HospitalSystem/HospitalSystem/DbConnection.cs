using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.OleDb;

namespace HospitalSystem
{
    class DbConnection
    {
        
        public static string conString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=E:\SRP 2025-26\HospitalDB.accdb";

        public static OleDbConnection GetConnection()
        {
            OleDbConnection con = new OleDbConnection(conString);
            return con;
        }
    }
}
