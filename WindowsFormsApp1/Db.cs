using System.Configuration;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
	public static class Db
	{
		public static SqlConnection Open()
		{
			var cs = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
			var conn = new SqlConnection(cs);
			conn.Open();
			return conn;
		}
	}
}
