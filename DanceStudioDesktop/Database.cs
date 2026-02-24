using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DanceStudioDesktop
{
	public class Database
	{
		private const string ConnectionString = "Server=localhost;Database=dancestudio;Uid=root;Pwd=;";

		public static List<Course> GetCourses()
		{
			var courses = new List<Course>();

			using (var conn = new MySqlConnection(ConnectionString))
			{
				conn.Open();
				string query = "SELECT id, name, type, length, instructor FROM courses";
				using (var cmd = new MySqlCommand(query, conn))
				using (var reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						long id = reader.GetInt64("id");
						string name = reader.GetString("name");
						string type = reader.GetString("type");
						int length = reader.GetInt32("length");
						string instructor = reader.GetString("instructor");

						courses.Add(new Course(id, name, type, length, instructor));
					}
					return courses;
				}
			}
		}

		public static bool DeleteCourse(long id)
		{
			using (MySqlConnection conn = new MySqlConnection(ConnectionString))
			{
				conn.Open();
				string query = "DELETE FROM courses WHERE id = @id";
				MySqlCommand cmd = new MySqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@id", id);
				int affectedRows = cmd.ExecuteNonQuery();
				return affectedRows == 1;
			}
		}
	}
}
