using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace StudentRegistration;

public static class DatabaseHelper
{
    public static string ConnectionString { get; private set; } = string.Empty;

    public static void InitializeDatabase()
    {
        string appDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string dbFolder = Path.Combine(appDataFolder, "StudentRegistrationDB");
        if (!Directory.Exists(dbFolder))
        {
            Directory.CreateDirectory(dbFolder);
        }
        string dbFile = Path.Combine(dbFolder, "UniversityDb.mdf");

        ConnectionString = $@"Data Source=(localdb)\MSSQLLocalDB;AttachDbFilename={dbFile};Integrated Security=True;Connect Timeout=30";

        if (!File.Exists(dbFile))
        {
            CreateDatabase(dbFile);
        }
        else
        {
            CreateTableIfNotExists();
        }
    }

    private static void CreateDatabase(string dbFile)
    {
        string masterConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True";
        using (SqlConnection conn = new SqlConnection(masterConnectionString))
        {
            conn.Open();
            string createDbQuery = $@"
                CREATE DATABASE [UniversityDb]
                ON PRIMARY (
                    NAME = UniversityDb_Data,
                    FILENAME = '{dbFile}'
                )";
            using (SqlCommand cmd = new SqlCommand(createDbQuery, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
        CreateTableIfNotExists();
    }

    private static void CreateTableIfNotExists()
    {
        using (SqlConnection conn = new SqlConnection(ConnectionString))
        {
            conn.Open();
            string createTableQuery = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Students' and xtype='U')
                CREATE TABLE Students (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    FullName NVARCHAR(100) NOT NULL,
                    Gender NVARCHAR(20) NOT NULL,
                    Major NVARCHAR(50) NOT NULL,
                    GPA DECIMAL(3,2) NOT NULL,
                    EnrollmentDate DATE NOT NULL
                )";
            using (SqlCommand cmd = new SqlCommand(createTableQuery, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }

    public static DataTable GetAllStudents()
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "SELECT * FROM Students ORDER BY Id DESC";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        return dt;
    }

    public static void InsertStudent(string fullName, string gender, string major, decimal gpa, DateTime enrollmentDate)
    {
        using (SqlConnection conn = new SqlConnection(ConnectionString))
        {
            conn.Open();
            string query = @"INSERT INTO Students (FullName, Gender, Major, GPA, EnrollmentDate) 
                             VALUES (@FullName, @Gender, @Major, @GPA, @EnrollmentDate)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Major", major);
                cmd.Parameters.AddWithValue("@GPA", gpa);
                cmd.Parameters.AddWithValue("@EnrollmentDate", enrollmentDate.Date);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public static void UpdateStudent(int id, string fullName, string gender, string major, decimal gpa, DateTime enrollmentDate)
    {
        using (SqlConnection conn = new SqlConnection(ConnectionString))
        {
            conn.Open();
            string query = @"UPDATE Students 
                             SET FullName=@FullName, Gender=@Gender, Major=@Major, GPA=@GPA, EnrollmentDate=@EnrollmentDate 
                             WHERE Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Major", major);
                cmd.Parameters.AddWithValue("@GPA", gpa);
                cmd.Parameters.AddWithValue("@EnrollmentDate", enrollmentDate.Date);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public static void DeleteStudent(int id)
    {
        using (SqlConnection conn = new SqlConnection(ConnectionString))
        {
            conn.Open();
            string query = "DELETE FROM Students WHERE Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
