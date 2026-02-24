using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DanceStudioDesktop
{
	public class Statistics
	{
		private static List<Course> courses = new List<Course>();

		public static void Run()
		{
			try
			{
				LoadCourses();
			}
			catch (Exception e)
			{
				Console.WriteLine("Nem sikerült kapcsolódni az adatbázishoz!");
				return;
			}

			CsoportosKurzusokSzama();
			LeghosszabbKurzus();
			OktatoKeresese();
		}

		private static void LoadCourses()
		{
			courses = Database.GetCourses();
		}

		public static void CsoportosKurzusokSzama()
		{
			int count = courses.Count(c => c.Type.Equals("group"));
			Console.WriteLine($"Csoportos kurzusok száma: {count}");
		}

		public static void LeghosszabbKurzus()
		{
			var leghosszabb = courses.OrderByDescending(c => c.Length).First();

			Console.WriteLine($"A leghosszabb kurzus: \n\tNév: {leghosszabb.Name}\n\tTípus: {leghosszabb.Type}\n\tHossz: {leghosszabb.Length}\n\tOktató: {leghosszabb.Instructor}");
		}

		public static void OktatoKeresese()
		{
			Console.Write("Adja meg egy kurzus nevét: ");
			string keresettNev = Console.ReadLine();
			
			Course talalat = courses.FirstOrDefault(c => c.Name.Equals(keresettNev));

			if (talalat == null)
			{
				Console.WriteLine("Nincs ilyen kurzus");
			}
			else
			{
				Console.WriteLine($"A megadott kurzus oktatója: {talalat.Instructor}");
			}
		}
	}
}
