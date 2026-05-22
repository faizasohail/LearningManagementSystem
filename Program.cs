using System;
using System.Data.SqlClient;
using System.Data;

namespace LearningManagementSystem
{
	internal class Program
	{
		// Apni connection string yahan set karo
		private static readonly string connectionString = "Data Source=DESKTOP-CV12PQE;Initial Catalog=LearningManagementSystem2;Integrated Security=True; TrustServerCertificate=True";

		static void Main(string[] args)
		{
			while (true)
			{
				Console.Clear();
				Console.WriteLine("╔════════════════════════════════════════╗");
				Console.WriteLine("║     LEARNING MANAGEMENT SYSTEM         ║");
				Console.WriteLine("╠════════════════════════════════════════╣");
				Console.WriteLine("║  1. Manage Teachers                    ║");
				Console.WriteLine("║  2. Manage Departments                 ║");
				Console.WriteLine("║  3. Manage Students                    ║");
				Console.WriteLine("║  4. Manage Courses                     ║");
				Console.WriteLine("║  5. Manage Enrollments                 ║");
				Console.WriteLine("║  6. Exit                               ║");
				Console.WriteLine("╚════════════════════════════════════════╝");
				Console.Write("Select an option (1-6): ");
				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1": TeacherManager.ManageTeachers(connectionString); break;
					case "2": DepartmentManager.ManageDepartments(connectionString); break;
					case "3": StudentManager.ManageStudents(connectionString); break;
					case "4": CourseManager.ManageCourses(connectionString); break;
					case "5": EnrollmentManager.ManageEnrollments(connectionString); break;
					case "6": Console.WriteLine("\nExiting... Goodbye!"); return;
					default: Console.WriteLine("❌ Invalid choice! Press any key..."); Console.ReadKey(); break;
				}
			}
		}
	}

	// Helper methods for safe input
	public static class InputHelper
	{
		public static int GetValidInt(string prompt)
		{
			int result;
			while (true)
			{
				Console.Write(prompt);
				string input = Console.ReadLine();
				if (int.TryParse(input, out result))
					return result;
				else
					Console.WriteLine("❌ Ghalat input! Sirf number likhein (jaise 1, 2, 3). Dobara koshish karein.");
			}
		}

		public static string GetValidEmail(string prompt)
		{
			string email;
			while (true)
			{
				Console.Write(prompt);
				email = Console.ReadLine();
				if (email.Contains("@") && !string.IsNullOrWhiteSpace(email))
					return email;
				else
					Console.WriteLine("❌ Invalid email! '@' symbol zaroori hai. Dobara likhein.");
			}
		}

		public static string GetNonEmptyString(string prompt)
		{
			string input;
			while (true)
			{
				Console.Write(prompt);
				input = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(input))
					return input;
				else
					Console.WriteLine("❌ Ye field empty nahi ho sakti. Dobara likhein.");
			}
		}
	}

	// ==================== TEACHER MANAGER ====================
	class TeacherManager
	{
		public static void ManageTeachers(string connStr)
		{
			while (true)
			{
				Console.Clear();
				Console.WriteLine("\n===== TEACHERS MANAGEMENT =====");
				Console.WriteLine("1. View All Teachers");
				Console.WriteLine("2. Add New Teacher");
				Console.WriteLine("3. Update Teacher");
				Console.WriteLine("4. Delete Teacher");
				Console.WriteLine("5. Back to Main Menu");
				Console.Write("Your choice: ");
				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1": ViewTeachers(connStr); break;
					case "2": InsertTeacher(connStr); break;
					case "3": UpdateTeacher(connStr); break;
					case "4": DeleteTeacher(connStr); break;
					case "5": return;
					default: Console.WriteLine("❌ Invalid choice! Press any key..."); Console.ReadKey(); break;
				}
			}
		}

		static void ViewTeachers(string connStr)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				try
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand("sp_ViewTeachers", conn);
					cmd.CommandType = CommandType.StoredProcedure;
					SqlDataReader reader = cmd.ExecuteReader();

					Console.WriteLine("\n╔════════╦════════════╦═══════════╦════════════════════════╦════════╦═════════════╦════════════════╗");
					Console.WriteLine("║  ID    ║ First Name ║ Last Name ║        Email          ║ Gender ║   Phone     ║ Department     ║");
					Console.WriteLine("╠════════╬════════════╬═══════════╬════════════════════════╬════════╬═════════════╬════════════════╣");

					while (reader.Read())
					{
						Console.WriteLine($"║ {reader["TeacherId"],-6} ║ {reader["FirstName"],-10} ║ {reader["LastName"],-9} ║ {reader["Email"],-22} ║ {reader["Gender"],-6} ║ {reader["Phone"],-11} ║ {reader["DepartmentName"],-14} ║");
					}
					Console.WriteLine("╚════════╩════════════╩═══════════╩════════════════════════╩════════╩═════════════╩════════════════╝");
					reader.Close();
				}
				catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
			}
			Console.WriteLine("\nPress any key to continue...");
			Console.ReadKey();
		}

		static void InsertTeacher(string connStr)
		{
			// Pehle departments dikhao
			Console.WriteLine("\nAvailable Departments:");
			ShowDepartments(connStr);

			string firstName = InputHelper.GetNonEmptyString("First Name: ");
			string lastName = InputHelper.GetNonEmptyString("Last Name: ");
			string email = InputHelper.GetValidEmail("Email (must contain @): ");
			string gender = InputHelper.GetNonEmptyString("Gender (Male/Female/Other): ");
			string phone = Console.ReadLine(); // phone optional, but we can allow empty
			Console.Write("Phone (optional): ");
			phone = Console.ReadLine();

			int deptId;
			while (true)
			{
				deptId = InputHelper.GetValidInt("Enter Department ID (number only): ");
				if (DepartmentExists(connStr, deptId))
					break;
				else
					Console.WriteLine("❌ Department ID exist nahi karta. Pehle Department list dekhein.");
			}

			using (SqlConnection conn = new SqlConnection(connStr))
			{
				try
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand("sp_InsertTeacher", conn);
					cmd.CommandType = CommandType.StoredProcedure;
					cmd.Parameters.AddWithValue("@FirstName", firstName);
					cmd.Parameters.AddWithValue("@LastName", lastName);
					cmd.Parameters.AddWithValue("@Email", email);
					cmd.Parameters.AddWithValue("@Gender", gender);
					cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
					cmd.Parameters.AddWithValue("@DepartmentId", deptId);
					cmd.ExecuteNonQuery();
					Console.WriteLine("\n✅ Teacher added successfully!");
				}
				catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
			}
			Console.WriteLine("\nPress any key to continue...");
			Console.ReadKey();
		}

		static void ShowDepartments(string connStr)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT DepartmentId, DepartmentName FROM Department", conn);
				SqlDataReader reader = cmd.ExecuteReader();
				while (reader.Read())
				{
					Console.WriteLine($"ID: {reader["DepartmentId"]} -> {reader["DepartmentName"]}");
				}
				reader.Close();
			}
		}

		static bool DepartmentExists(string connStr, int deptId)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM Department WHERE DepartmentId = @id", conn);
				cmd.Parameters.AddWithValue("@id", deptId);
				int count = (int)cmd.ExecuteScalar();
				return count > 0;
			}
		}

		static void UpdateTeacher(string connStr)
		{
			int id = InputHelper.GetValidInt("Teacher ID to update: ");

			Console.Write("New First Name (leave blank to skip): "); string fname = Console.ReadLine();
			Console.Write("New Last Name (skip): "); string lname = Console.ReadLine();
			Console.Write("New Email (skip): "); string email = Console.ReadLine();
			Console.Write("New Phone (skip): "); string phone = Console.ReadLine();
			Console.Write("New Department ID (skip, number): ");
			string deptInput = Console.ReadLine();
			int? deptId = null;
			if (!string.IsNullOrWhiteSpace(deptInput))
			{
				if (int.TryParse(deptInput, out int d))
					deptId = d;
				else
					Console.WriteLine("⚠️ Department ID number nahi hai, isliye skip kiya gaya.");
			}

			using (SqlConnection conn = new SqlConnection(connStr))
			{
				try
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand("sp_UpdateTeacher", conn);
					cmd.CommandType = CommandType.StoredProcedure;
					cmd.Parameters.AddWithValue("@TeacherId", id);
					cmd.Parameters.AddWithValue("@FirstName", string.IsNullOrWhiteSpace(fname) ? (object)DBNull.Value : fname);
					cmd.Parameters.AddWithValue("@LastName", string.IsNullOrWhiteSpace(lname) ? (object)DBNull.Value : lname);
					cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
					cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
					cmd.Parameters.AddWithValue("@DepartmentId", deptId ?? (object)DBNull.Value);
					cmd.ExecuteNonQuery();
					Console.WriteLine("\n✅ Teacher updated successfully!");
				}
				catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
			}
			Console.WriteLine("\nPress any key to continue...");
			Console.ReadKey();
		}

		static void DeleteTeacher(string connStr)
		{
			int id = InputHelper.GetValidInt("Teacher ID to delete: ");
			Console.Write("Are you sure? (y/n): ");
			if (Console.ReadLine().ToLower() == "y")
			{
				using (SqlConnection conn = new SqlConnection(connStr))
				{
					try
					{
						conn.Open();
						SqlCommand cmd = new SqlCommand("sp_DeleteTeacher", conn);
						cmd.CommandType = CommandType.StoredProcedure;
						cmd.Parameters.AddWithValue("@TeacherId", id);
						cmd.ExecuteNonQuery();
						Console.WriteLine("\n✅ Teacher deleted successfully!");
					}
					catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
				}
			}
			Console.WriteLine("\nPress any key to continue...");
			Console.ReadKey();
		}
	}

	// ==================== DEPARTMENT MANAGER ====================
	class DepartmentManager
	{
		public static void ManageDepartments(string connStr)
		{
			while (true)
			{
				Console.Clear();
				Console.WriteLine("\n===== DEPARTMENT MANAGEMENT =====");
				Console.WriteLine("1. View Departments");
				Console.WriteLine("2. Add Department");
				Console.WriteLine("3. Update Department");
				Console.WriteLine("4. Delete Department");
				Console.WriteLine("5. Back");
				Console.Write("Choice: ");
				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1": ViewDepartments(connStr); break;
					case "2": InsertDepartment(connStr); break;
					case "3": UpdateDepartment(connStr); break;
					case "4": DeleteDepartment(connStr); break;
					case "5": return;
					default: Console.WriteLine("❌ Invalid!"); Console.ReadKey(); break;
				}
			}
		}

		static void ViewDepartments(string connStr)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT DepartmentId, DepartmentName, DepartmentCode FROM Department", conn);
				SqlDataReader reader = cmd.ExecuteReader();
				Console.WriteLine("\n╔════════════╦════════════════════════╦════════════════╗");
				Console.WriteLine("║ Dept ID    ║ Department Name        ║ Dept Code      ║");
				Console.WriteLine("╠════════════╬════════════════════════╬════════════════╣");
				while (reader.Read())
					Console.WriteLine($"║ {reader["DepartmentId"],-10} ║ {reader["DepartmentName"],-22} ║ {reader["DepartmentCode"],-14} ║");
				Console.WriteLine("╚════════════╩════════════════════════╩════════════════╝");
				reader.Close();
			}
			Console.ReadKey();
		}

		static void InsertDepartment(string connStr)
		{
			string name = InputHelper.GetNonEmptyString("Department Name: ");
			string code = InputHelper.GetNonEmptyString("Department Code: ");
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("INSERT INTO Department (DepartmentName, DepartmentCode) VALUES (@name, @code)", conn);
				cmd.Parameters.AddWithValue("@name", name);
				cmd.Parameters.AddWithValue("@code", code);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Department added.");
			}
			Console.ReadKey();
		}

		static void UpdateDepartment(string connStr)
		{
			int id = InputHelper.GetValidInt("Department ID: ");
			Console.Write("New Name (skip): "); string name = Console.ReadLine();
			Console.Write("New Code (skip): "); string code = Console.ReadLine();
			string query = "UPDATE Department SET DepartmentName = COALESCE(NULLIF(@name,''), DepartmentName), DepartmentCode = COALESCE(NULLIF(@code,''), DepartmentCode) WHERE DepartmentId = @id";
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@name", name);
				cmd.Parameters.AddWithValue("@code", code);
				cmd.Parameters.AddWithValue("@id", id);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Department updated.");
			}
			Console.ReadKey();
		}

		static void DeleteDepartment(string connStr)
		{
			int id = InputHelper.GetValidInt("Department ID: ");
			Console.Write("Confirm (y/n): ");
			if (Console.ReadLine().ToLower() == "y")
			{
				using (SqlConnection conn = new SqlConnection(connStr))
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand("DELETE FROM Department WHERE DepartmentId = @id", conn);
					cmd.Parameters.AddWithValue("@id", id);
					cmd.ExecuteNonQuery();
					Console.WriteLine("✅ Department deleted.");
				}
			}
			Console.ReadKey();
		}
	}

	// ==================== STUDENT MANAGER ====================
	class StudentManager
	{
		public static void ManageStudents(string connStr)
		{
			while (true)
			{
				Console.Clear();
				Console.WriteLine("\n===== STUDENT MANAGEMENT =====");
				Console.WriteLine("1. View Students");
				Console.WriteLine("2. Add Student");
				Console.WriteLine("3. Update Student");
				Console.WriteLine("4. Delete Student");
				Console.WriteLine("5. Back");
				Console.Write("Choice: ");
				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1": ViewStudents(connStr); break;
					case "2": AddStudent(connStr); break;
					case "3": UpdateStudent(connStr); break;
					case "4": DeleteStudent(connStr); break;
					case "5": return;
					default: Console.WriteLine("❌ Invalid!"); Console.ReadKey(); break;
				}
			}
		}

		static void ViewStudents(string connStr)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT StudentId, FirstName, LastName, Email, Phone, EnrollmentDate FROM Students", conn);
				SqlDataReader reader = cmd.ExecuteReader();
				Console.WriteLine("\n╔════╦════════════╦═══════════╦════════════════════════╦═════════════╦════════════╗");
				Console.WriteLine("║ ID ║ First Name ║ Last Name ║ Email                  ║ Phone       ║ Enrolled   ║");
				Console.WriteLine("╠════╬════════════╬═══════════╬════════════════════════╬═════════════╬════════════╣");
				while (reader.Read())
					Console.WriteLine($"║ {reader["StudentId"],-2} ║ {reader["FirstName"],-10} ║ {reader["LastName"],-9} ║ {reader["Email"],-22} ║ {reader["Phone"],-11} ║ {reader["EnrollmentDate"],-10} ║");
				Console.WriteLine("╚════╩════════════╩═══════════╩════════════════════════╩═════════════╩════════════╝");
				reader.Close();
			}
			Console.ReadKey();
		}

		static void AddStudent(string connStr)
		{
			string fname = InputHelper.GetNonEmptyString("First Name: ");
			string lname = InputHelper.GetNonEmptyString("Last Name: ");
			string email = InputHelper.GetValidEmail("Email: ");
			string gender = InputHelper.GetNonEmptyString("Gender: ");
			Console.Write("Phone: "); string phone = Console.ReadLine();
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("INSERT INTO Students (FirstName, LastName, Email, Gender, Phone) VALUES (@f, @l, @e, @g, @p)", conn);
				cmd.Parameters.AddWithValue("@f", fname);
				cmd.Parameters.AddWithValue("@l", lname);
				cmd.Parameters.AddWithValue("@e", email);
				cmd.Parameters.AddWithValue("@g", gender);
				cmd.Parameters.AddWithValue("@p", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Student added.");
			}
			Console.ReadKey();
		}

		static void UpdateStudent(string connStr)
		{
			int id = InputHelper.GetValidInt("Student ID: ");
			Console.Write("New First Name (skip): "); string fname = Console.ReadLine();
			Console.Write("New Last Name (skip): "); string lname = Console.ReadLine();
			Console.Write("New Phone (skip): "); string phone = Console.ReadLine();
			string query = "UPDATE Students SET FirstName = COALESCE(NULLIF(@f,''), FirstName), LastName = COALESCE(NULLIF(@l,''), LastName), Phone = COALESCE(NULLIF(@p,''), Phone) WHERE StudentId = @id";
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@f", fname);
				cmd.Parameters.AddWithValue("@l", lname);
				cmd.Parameters.AddWithValue("@p", phone);
				cmd.Parameters.AddWithValue("@id", id);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Student updated.");
			}
			Console.ReadKey();
		}

		static void DeleteStudent(string connStr)
		{
			int id = InputHelper.GetValidInt("Student ID: ");
			Console.Write("Confirm (y/n): ");
			if (Console.ReadLine().ToLower() == "y")
			{
				using (SqlConnection conn = new SqlConnection(connStr))
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand("DELETE FROM Students WHERE StudentId = @id", conn);
					cmd.Parameters.AddWithValue("@id", id);
					cmd.ExecuteNonQuery();
					Console.WriteLine("✅ Student deleted.");
				}
			}
			Console.ReadKey();
		}
	}

	// ==================== COURSE MANAGER ====================
	class CourseManager
	{
		public static void ManageCourses(string connStr)
		{
			while (true)
			{
				Console.Clear();
				Console.WriteLine("\n===== COURSE MANAGEMENT =====");
				Console.WriteLine("1. View Courses");
				Console.WriteLine("2. Add Course");
				Console.WriteLine("3. Update Course");
				Console.WriteLine("4. Delete Course");
				Console.WriteLine("5. Assign Teacher to Course");
				Console.WriteLine("6. Back");
				Console.Write("Choice: ");
				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1": ViewCourses(connStr); break;
					case "2": AddCourse(connStr); break;
					case "3": UpdateCourse(connStr); break;
					case "4": DeleteCourse(connStr); break;
					case "5": AssignTeacher(connStr); break;
					case "6": return;
					default: Console.WriteLine("❌ Invalid!"); Console.ReadKey(); break;
				}
			}
		}

		static void ViewCourses(string connStr)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				string query = @"SELECT c.CourseId, c.CourseName, c.CourseCode, c.Credits, 
                                        t.FirstName + ' ' + t.LastName AS Teacher 
                                 FROM Courses c LEFT JOIN Teachers t ON c.TeacherId = t.TeacherId";
				SqlCommand cmd = new SqlCommand(query, conn);
				SqlDataReader reader = cmd.ExecuteReader();
				Console.WriteLine("\n╔════╦════════════════════════╦════════════╦═════════╦══════════════════╗");
				Console.WriteLine("║ ID ║ Course Name            ║ Code       ║ Credits ║ Teacher          ║");
				Console.WriteLine("╠════╬════════════════════════╬════════════╬═════════╬══════════════════╣");
				while (reader.Read())
					Console.WriteLine($"║ {reader["CourseId"],-2} ║ {reader["CourseName"],-22} ║ {reader["CourseCode"],-10} ║ {reader["Credits"],-7} ║ {reader["Teacher"],-16} ║");
				Console.WriteLine("╚════╩════════════════════════╩════════════╩═════════╩══════════════════╝");
				reader.Close();
			}
			Console.ReadKey();
		}

		static void AddCourse(string connStr)
		{
			string name = InputHelper.GetNonEmptyString("Course Name: ");
			string code = InputHelper.GetNonEmptyString("Course Code: ");
			int credits = InputHelper.GetValidInt("Credits: ");
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("INSERT INTO Courses (CourseName, CourseCode, Credits) VALUES (@n, @c, @cr)", conn);
				cmd.Parameters.AddWithValue("@n", name);
				cmd.Parameters.AddWithValue("@c", code);
				cmd.Parameters.AddWithValue("@cr", credits);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Course added.");
			}
			Console.ReadKey();
		}

		static void UpdateCourse(string connStr)
		{
			int id = InputHelper.GetValidInt("Course ID: ");
			Console.Write("New Name (skip): "); string name = Console.ReadLine();
			Console.Write("New Code (skip): "); string code = Console.ReadLine();
			Console.Write("New Credits (skip): ");
			string credInput = Console.ReadLine();
			int? newCredits = null;
			if (!string.IsNullOrWhiteSpace(credInput) && int.TryParse(credInput, out int c))
				newCredits = c;
			else if (!string.IsNullOrWhiteSpace(credInput))
				Console.WriteLine("⚠️ Credits number nahi hai, skip kiya.");
			string query = @"UPDATE Courses SET 
                            CourseName = COALESCE(NULLIF(@name,''), CourseName),
                            CourseCode = COALESCE(NULLIF(@code,''), CourseCode),
                            Credits = COALESCE(@cred, Credits)
                            WHERE CourseId = @id";
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@name", name);
				cmd.Parameters.AddWithValue("@code", code);
				cmd.Parameters.AddWithValue("@cred", newCredits ?? (object)DBNull.Value);
				cmd.Parameters.AddWithValue("@id", id);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Course updated.");
			}
			Console.ReadKey();
		}

		static void DeleteCourse(string connStr)
		{
			int id = InputHelper.GetValidInt("Course ID: ");
			Console.Write("Confirm (y/n): ");
			if (Console.ReadLine().ToLower() == "y")
			{
				using (SqlConnection conn = new SqlConnection(connStr))
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand("DELETE FROM Courses WHERE CourseId = @id", conn);
					cmd.Parameters.AddWithValue("@id", id);
					cmd.ExecuteNonQuery();
					Console.WriteLine("✅ Course deleted.");
				}
			}
			Console.ReadKey();
		}

		static void AssignTeacher(string connStr)
		{
			int cid = InputHelper.GetValidInt("Course ID: ");
			int tid = InputHelper.GetValidInt("Teacher ID: ");
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("UPDATE Courses SET TeacherId = @tid WHERE CourseId = @cid", conn);
				cmd.Parameters.AddWithValue("@tid", tid);
				cmd.Parameters.AddWithValue("@cid", cid);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Teacher assigned to course.");
			}
			Console.ReadKey();
		}
	}

	// ==================== ENROLLMENT MANAGER ====================
	class EnrollmentManager
	{
		public static void ManageEnrollments(string connStr)
		{
			while (true)
			{
				Console.Clear();
				Console.WriteLine("\n===== ENROLLMENT MANAGEMENT =====");
				Console.WriteLine("1. Enroll Student in Course");
				Console.WriteLine("2. View All Enrollments");
				Console.WriteLine("3. Assign/Update Grade");
				Console.WriteLine("4. Back");
				Console.Write("Choice: ");
				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1": EnrollStudent(connStr); break;
					case "2": ViewEnrollments(connStr); break;
					case "3": AssignGrade(connStr); break;
					case "4": return;
					default: Console.WriteLine("❌ Invalid!"); Console.ReadKey(); break;
				}
			}
		}

		static void EnrollStudent(string connStr)
		{
			int sid = InputHelper.GetValidInt("Student ID: ");
			int cid = InputHelper.GetValidInt("Course ID: ");
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("INSERT INTO Enrollments (StudentId, CourseId) VALUES (@s, @c)", conn);
				cmd.Parameters.AddWithValue("@s", sid);
				cmd.Parameters.AddWithValue("@c", cid);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Student enrolled in course.");
			}
			Console.ReadKey();
		}

		static void ViewEnrollments(string connStr)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				string query = @"SELECT e.EnrollmentId, s.FirstName + ' ' + s.LastName AS Student, 
                                        c.CourseName, e.Grade, e.EnrollmentDate
                                 FROM Enrollments e
                                 JOIN Students s ON e.StudentId = s.StudentId
                                 JOIN Courses c ON e.CourseId = c.CourseId";
				SqlCommand cmd = new SqlCommand(query, conn);
				SqlDataReader reader = cmd.ExecuteReader();
				Console.WriteLine("\n╔══════════╦════════════════════╦════════════════════════╦═══════╦════════════╗");
				Console.WriteLine("║ EnrollID ║ Student Name       ║ Course Name           ║ Grade ║ Date       ║");
				Console.WriteLine("╠══════════╬════════════════════╬════════════════════════╬═══════╬════════════╣");
				while (reader.Read())
					Console.WriteLine($"║ {reader["EnrollmentId"],-8} ║ {reader["Student"],-18} ║ {reader["CourseName"],-22} ║ {reader["Grade"],-5} ║ {reader["EnrollmentDate"],-10} ║");
				Console.WriteLine("╚══════════╩════════════════════╩════════════════════════╩═══════╩════════════╝");
				reader.Close();
			}
			Console.ReadKey();
		}

		static void AssignGrade(string connStr)
		{
			int eid = InputHelper.GetValidInt("Enrollment ID: ");
			Console.Write("Grade (A, B+, C, etc.): "); string grade = Console.ReadLine();
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("UPDATE Enrollments SET Grade = @g WHERE EnrollmentId = @id", conn);
				cmd.Parameters.AddWithValue("@g", grade);
				cmd.Parameters.AddWithValue("@id", eid);
				cmd.ExecuteNonQuery();
				Console.WriteLine("✅ Grade assigned.");
			}
			Console.ReadKey();
		}
	}
}