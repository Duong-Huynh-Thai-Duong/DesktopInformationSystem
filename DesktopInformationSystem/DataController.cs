using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient; // Requires the NuGet package installed

namespace DesktopInformationSystem
{
    // MVC ARCHITECTURE: The Controller acts as the central brain of the application.
    // It isolates the database logic from the View, ensuring the UI never interacts directly with MySQL.
    public class DataController
    {
        // Maintains an in-memory collection of users in order to fulfill the coursework requirement 
        // for handling an "unknown number of objects" via a dynamic data structure.
        private List<Person> users = new List<Person>();

        // Defines the connection string required to authenticate and connect to the local XAMPP database server.
        private string dbConnection = "Server=localhost; Database=desktopinformationsystem; Uid=root; Pwd=;";

        // CREATE: ADD NEW DATA 
        public void AddUser(Person p)
        {
            // The 'using' block automatically disposes of the connection when finished in order to 
            // return it to the connection pool, strictly preventing memory leaks and database lockouts.
            using (MySqlConnection conn = new MySqlConnection(dbConnection))
            {
                conn.Open();

                // SECURITY: We use Parameterized Queries (e.g., @Name) instead of string concatenation 
                // in order to neutralize SQL Injection attacks and safely handle special characters like apostrophes.
                string query = "INSERT INTO Users (Name, Telephone, Email, Role, Salary, Subject1, Subject2, Subject3, IsFullTime, WorkingHours) " +
                               "VALUES (@Name, @Phone, @Email, @Role, @Salary, @Sub1, @Sub2, @Sub3, @IsFullTime, @Hours)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Bind the base attributes shared by all derived classes in the Person hierarchy
                    cmd.Parameters.AddWithValue("@Name", p.Name);
                    cmd.Parameters.AddWithValue("@Phone", p.Telephone);
                    cmd.Parameters.AddWithValue("@Email", p.Email);
                    cmd.Parameters.AddWithValue("@Role", p.Role);

                    // SCHEMA MANAGEMENT: Because we use a flattened database table (Table-Per-Hierarchy), 
                    // we must preemptively set all role-specific columns to DBNull in order to prevent MySQL crash errors.
                    cmd.Parameters.AddWithValue("@Salary", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sub1", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sub2", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sub3", DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsFullTime", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Hours", DBNull.Value);

                    // POLYMORPHISM IN ACTION: We utilize C# pattern matching (the 'is' keyword) to identify 
                    // the exact derived type at runtime in order to overwrite the DBNulls with actual data.
                    if (p is Teacher t)
                    {
                        cmd.Parameters["@Salary"].Value = t.Salary;
                        cmd.Parameters["@Sub1"].Value = t.Subject1;
                        cmd.Parameters["@Sub2"].Value = t.Subject2;
                    }
                    else if (p is Admin a)
                    {
                        cmd.Parameters["@Salary"].Value = a.Salary;
                        cmd.Parameters["@IsFullTime"].Value = a.IsFullTime;
                        cmd.Parameters["@Hours"].Value = a.WorkingHours;
                    }
                    else if (p is Student s)
                    {
                        cmd.Parameters["@Sub1"].Value = s.Subject1;
                        cmd.Parameters["@Sub2"].Value = s.Subject2;
                        cmd.Parameters["@Sub3"].Value = s.Subject3;
                    }

                    cmd.ExecuteNonQuery(); // Execute the transaction against the database
                }
            }
        }

        // READ: VIEW ALL EXISTING DATA 
        public List<Person> GetAllUsers()
        {
            // Clear the existing in-memory list before fetching in order to prevent data duplication upon refreshing
            users.Clear();

            using (MySqlConnection conn = new MySqlConnection(dbConnection))
            {
                conn.Open();
                string query = "SELECT * FROM Users";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    // Iterate through every row returned by the database
                    while (reader.Read())
                    {
                        // 1. Extract the primary key and base attributes
                        int id = Convert.ToInt32(reader["Id"]);
                        string name = reader["Name"].ToString();
                        string phone = reader["Telephone"].ToString();
                        string email = reader["Email"].ToString();
                        string role = reader["Role"].ToString();

                        Person newPerson = null;

                        // 2. ORM (Object-Relational Mapping): Read the 'Role' column to determine which 
                        // specific derived class to instantiate, explicitly handling DBNull conversions safely.
                        if (role == "Teacher")
                        {
                            double salary = reader["Salary"] != DBNull.Value ? Convert.ToDouble(reader["Salary"]) : 0;
                            string sub1 = reader["Subject1"].ToString();
                            string sub2 = reader["Subject2"].ToString();
                            newPerson = new Teacher(name, phone, email, salary, sub1, sub2);
                        }
                        else if (role == "Admin")
                        {
                            double salary = reader["Salary"] != DBNull.Value ? Convert.ToDouble(reader["Salary"]) : 0;
                            bool isFullTime = reader["IsFullTime"] != DBNull.Value && Convert.ToBoolean(reader["IsFullTime"]);
                            int hours = reader["WorkingHours"] != DBNull.Value ? Convert.ToInt32(reader["WorkingHours"]) : 0;
                            newPerson = new Admin(name, phone, email, salary, isFullTime, hours);
                        }
                        else if (role == "Student")
                        {
                            string sub1 = reader["Subject1"].ToString();
                            string sub2 = reader["Subject2"].ToString();
                            string sub3 = reader["Subject3"].ToString();
                            newPerson = new Student(name, phone, email, sub1, sub2, sub3);
                        }

                        // 3. Attach the database ID to the object in memory in order to maintain 
                        // a direct link for future Update or Delete operations.
                        if (newPerson != null)
                        {
                            newPerson.Id = id;
                            users.Add(newPerson);
                        }
                    }
                }
            }
            return users;
        }

        // DELETE: REMOVE EXISTING DATA 
        public void DeleteUser(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(dbConnection))
            {
                conn.Open();
                // We use the exact primary key (Id) in order to guarantee we delete only the intended row
                string query = "DELETE FROM Users WHERE Id = @Id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // UPDATE: MODIFY EXISTING DATA 
        public void UpdateUser(Person p)
        {
            using (MySqlConnection conn = new MySqlConnection(dbConnection))
            {
                conn.Open();
                // Overwrites the entire row's data. The WHERE clause ensures we only update the specific record 
                // associated with the user we selected in the DataGridView.
                string query = "UPDATE Users SET Name=@Name, Telephone=@Phone, Email=@Email, " +
                               "Salary=@Salary, Subject1=@Sub1, Subject2=@Sub2, Subject3=@Sub3, " +
                               "IsFullTime=@IsFullTime, WorkingHours=@Hours WHERE Id=@Id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", p.Id);
                    cmd.Parameters.AddWithValue("@Name", p.Name);
                    cmd.Parameters.AddWithValue("@Phone", p.Telephone);
                    cmd.Parameters.AddWithValue("@Email", p.Email);

                    // Re-apply null defaults to ensure we clear out old data if necessary
                    cmd.Parameters.AddWithValue("@Salary", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sub1", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sub2", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sub3", DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsFullTime", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Hours", DBNull.Value);

                    // Polymorphic extraction to bind the specific updated attributes to the SQL parameters
                    if (p is Teacher t)
                    {
                        cmd.Parameters["@Salary"].Value = t.Salary;
                        cmd.Parameters["@Sub1"].Value = t.Subject1;
                        cmd.Parameters["@Sub2"].Value = t.Subject2;
                    }
                    else if (p is Admin a)
                    {
                        cmd.Parameters["@Salary"].Value = a.Salary;
                        cmd.Parameters["@IsFullTime"].Value = a.IsFullTime;
                        cmd.Parameters["@Hours"].Value = a.WorkingHours;
                    }
                    else if (p is Student s)
                    {
                        cmd.Parameters["@Sub1"].Value = s.Subject1;
                        cmd.Parameters["@Sub2"].Value = s.Subject2;
                        cmd.Parameters["@Sub3"].Value = s.Subject3;
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // READ / FILTER: VIEW BY USER GROUP 
        public List<Person> GetUsersByRole(string targetRole)
        {
            List<Person> filteredList = new List<Person>();

            // EFFICIENCY: Rather than hitting the database with a brand new SQL 'WHERE' query, 
            // we retrieve the full list and filter it in memory using C# logic.
            List<Person> allUsers = GetAllUsers();

            // Iterate through the master list in order to isolate objects matching the requested group
            foreach (Person p in allUsers)
            {
                if (p.Role == targetRole)
                {
                    filteredList.Add(p);
                }
            }

            return filteredList;
        }
    }
}