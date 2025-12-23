using System.Globalization;

namespace _8_Sample_Model_Binding_Validation.Extensions
{
	public static class DateExtensions
	{
		public static string ToPersinaDate(this DateTime date)
		{
			PersianCalendar pc = new PersianCalendar();
			return $"{pc.GetYear(date)}/{pc.GetMonth(date)}/{pc.GetDayOfMonth(date)}";
		}

		public static DateTime ToGregorianDate(this string? persianDate)
		{
			if (string.IsNullOrEmpty(persianDate)) return DateTime.Now;

			PersianCalendar pc = new PersianCalendar();
			var persianDateSections = persianDate.Split('/', StringSplitOptions.RemoveEmptyEntries);
			if (persianDateSections.Length < 3) return DateTime.Now;

			int pYear = int.TryParse(persianDateSections[0], CultureInfo.InvariantCulture, out int year) ? year : 1404;
			int pMonth = int.TryParse(persianDateSections[1], CultureInfo.InvariantCulture, out int month) ? month : 10;
			int pDay = int.TryParse(persianDateSections[2], CultureInfo.InvariantCulture, out int day) ? day: 26;

			DateTime date = new DateTime(pYear, pMonth, pDay, pc);

			return date;
		}
	}
}
