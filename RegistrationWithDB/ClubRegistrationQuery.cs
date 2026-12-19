using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    public class ClubRegistrationQuery
    {
        // Table 2
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        // Choices shown in the Gender and Program drop-downs of both forms
        public static readonly string[] Genders = { "Male", "Female" };
        public static readonly string[] Programs =
        {
            "BS in Computer Science",
            "BS in Information Technology",
            "BS in Business Administration",
            "BS in Hospitality Management"
        };

        // Step 6
        public ClubRegistrationQuery()
        {
            // Same kind of string that Server Explorer > ClubDB.mdf > Properties shows.
            // |DataDirectory| is the folder of the running .exe (bin\Debug).
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\ClubDB.mdf;Integrated Security=True";
            sqlConnect = new SqlConnection(connectionString);
            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        // Steps 2 and 3 done in code: makes ClubDB.mdf and the ClubMembers table if they are not there yet.
        // If you already added ClubDB.mdf with Visual Studio (Service-Based Database), this just leaves it alone.
        public void CreateDatabaseIfMissing()
        {
            string mdfPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ClubDB.mdf");

            if (!File.Exists(mdfPath))
            {
                string tempName = "ClubDB_" + Guid.NewGuid().ToString("N");
                using (SqlConnection master = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True"))
                {
                    master.Open();
                    new SqlCommand("CREATE DATABASE [" + tempName + "] ON (NAME = ClubDB, FILENAME = '" + mdfPath.Replace("'", "''") + "')", master).ExecuteNonQuery();
                    // Detach so the file can be attached by AttachDbFilename above
                    new SqlCommand("EXEC sp_detach_db @dbname = N'" + tempName + "', @skipchecks = 'true'", master).ExecuteNonQuery();
                }
            }

            sqlCommand = new SqlCommand(
                "IF OBJECT_ID(N'dbo.ClubMembers', N'U') IS NULL " +
                "CREATE TABLE ClubMembers (" +
                "ID INT NOT NULL PRIMARY KEY, " +
                "StudentId BIGINT NOT NULL UNIQUE, " +
                "FirstName VARCHAR(50) NOT NULL, " +
                "MiddleName VARCHAR(50) NOT NULL, " +
                "LastName VARCHAR(50) NOT NULL, " +
                "Age INT NOT NULL, " +
                "Gender VARCHAR(50) NOT NULL, " +
                "Program VARCHAR(50) NOT NULL)", sqlConnect);
            try { sqlConnect.Open(); sqlCommand.ExecuteNonQuery(); }
            finally { sqlConnect.Close(); }
        }

        // Step 7
        public bool DisplayList()
        {
            string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers ORDER BY ID";
            sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);
            dataTable.Clear();
            sqlAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;
            return true;
        }

        // Step 8 (the given code, with the two mistakes fixed:
        //   1. "@RegistrationID" is not used by the INSERT, so that line is removed.
        //   2. "@StudentID" must be BigInt like the column, not VarChar.)
        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand("INSERT INTO ClubMembers VALUES(@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnect);
            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

            try { sqlConnect.Open(); sqlCommand.ExecuteNonQuery(); }
            finally { sqlConnect.Close(); }
            return true;
        }

        // Highest ID already in the table, so the next registration continues the count
        public int GetLastId()
        {
            sqlCommand = new SqlCommand("SELECT ISNULL(MAX(ID), 0) FROM ClubMembers", sqlConnect);
            try { sqlConnect.Open(); return Convert.ToInt32(sqlCommand.ExecuteScalar()); }
            finally { sqlConnect.Close(); }
        }

        // Challenge: the Student IDs for the drop-down of FrmUpdateMember
        public List<long> GetStudentIds()
        {
            List<long> ids = new List<long>();
            sqlCommand = new SqlCommand("SELECT StudentId FROM ClubMembers ORDER BY ID", sqlConnect);
            try
            {
                sqlConnect.Open();
                sqlReader = sqlCommand.ExecuteReader();
                while (sqlReader.Read())
                    ids.Add(sqlReader.GetInt64(0));
            }
            finally
            {
                if (sqlReader != null) sqlReader.Close();
                sqlConnect.Close();
            }
            return ids;
        }

        // Challenge: read one member into _FirstName, _MiddleName, _LastName, _Age, _Gender, _Program
        public bool SelectMember(long StudentID)
        {
            sqlCommand = new SqlCommand("SELECT FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers WHERE StudentId = @StudentID", sqlConnect);
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            try
            {
                sqlConnect.Open();
                sqlReader = sqlCommand.ExecuteReader();
                if (!sqlReader.Read())
                    return false;
                _FirstName = Convert.ToString(sqlReader["FirstName"]);
                _MiddleName = Convert.ToString(sqlReader["MiddleName"]);
                _LastName = Convert.ToString(sqlReader["LastName"]);
                _Age = Convert.ToInt32(sqlReader["Age"]);
                _Gender = Convert.ToString(sqlReader["Gender"]);
                _Program = Convert.ToString(sqlReader["Program"]);
                return true;
            }
            finally
            {
                if (sqlReader != null) sqlReader.Close();
                sqlConnect.Close();
            }
        }

        // Challenge: SQL UPDATE with a WHERE clause so only the chosen student changes
        public bool UpdateMember(long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand("UPDATE ClubMembers SET FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, Age = @Age, Gender = @Gender, Program = @Program WHERE StudentId = @StudentID", sqlConnect);
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;

            try { sqlConnect.Open(); return sqlCommand.ExecuteNonQuery() > 0; }
            finally { sqlConnect.Close(); }
        }
    }
}