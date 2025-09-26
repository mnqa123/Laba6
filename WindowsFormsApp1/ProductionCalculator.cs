using System;
using System.Data;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
	public static class ProductionCalculator
	{
		// Returns -1 on invalid input or lookup failures
		public static int CalculateRequiredMaterial(
			int productTypeId,
			int materialTypeId,
			int productQuantity,
			double productParamA,
			double productParamB)
		{
			if (productTypeId <= 0 || materialTypeId <= 0 || productQuantity <= 0) return -1;
			if (productParamA <= 0 || productParamB <= 0) return -1;

			double productTypeCoefficient;
			double materialWastePercent;

			try
			{
				using (var conn = Db.Open())
				{
					// Assume tables: Тип_продукции(ID_типа, Коэффициент), Тип_материала(ID_типа, Процент_брака)
					using (var cmd = new SqlCommand("SELECT Коэффициент FROM dbo.[Тип_продукции] WHERE ID_типа = @pid", conn))
					{
						cmd.Parameters.Add(new SqlParameter("@pid", SqlDbType.Int) { Value = productTypeId });
						var obj = cmd.ExecuteScalar();
						if (obj == null || obj == DBNull.Value) return -1;
						productTypeCoefficient = Convert.ToDouble(obj);
					}

					using (var cmd = new SqlCommand("SELECT Процент_брака FROM dbo.[Тип_материала] WHERE ID_типа = @mid", conn))
					{
						cmd.Parameters.Add(new SqlParameter("@mid", SqlDbType.Int) { Value = materialTypeId });
						var obj = cmd.ExecuteScalar();
						if (obj == null || obj == DBNull.Value) return -1;
						materialWastePercent = Convert.ToDouble(obj);
					}
				}
			}
			catch
			{
				return -1;
			}

			double materialPerUnit = productParamA * productParamB * productTypeCoefficient;
			double total = materialPerUnit * productQuantity;
			double withWaste = total * (1.0 + materialWastePercent / 100.0);
			int result = (int)Math.Ceiling(withWaste);
			return result > 0 ? result : -1;
		}

		// Manual overload: coefficient and waste passed directly
		public static int CalculateRequiredMaterialManual(
			int productQuantity,
			double productParamA,
			double productParamB,
			double productTypeCoefficient,
			double materialWastePercent)
		{
			if (productQuantity <= 0) return -1;
			if (productParamA <= 0 || productParamB <= 0) return -1;
			if (productTypeCoefficient <= 0 || materialWastePercent < 0) return -1;

			double materialPerUnit = productParamA * productParamB * productTypeCoefficient;
			double total = materialPerUnit * productQuantity;
			double withWaste = total * (1.0 + materialWastePercent / 100.0);
			int result = (int)Math.Ceiling(withWaste);
			return result > 0 ? result : -1;
		}
	}
}
