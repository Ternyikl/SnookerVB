using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SnookerVB
{
	internal class Snooker
	{
		List<Versenyzo> versenyzok;

		public Snooker()
		{
			versenyzok = new List<Versenyzo>();
			Beolvas("snooker.txt");
			Console.WriteLine();
			Console.WriteLine($"3. feladat: A világ ranglistán: {versenyzok.Count}");
			Console.WriteLine();
			F04();
			Console.WriteLine();
			F05();
			Console.WriteLine();
			Console.WriteLine($"6. felafat: A verenyzök között {(F06() ? "Van" : "Nincs")} norvég versenyző.");
			Console.WriteLine();
			F07();
		}

		private void Beolvas(string v)
		{
			StreamReader sr = new StreamReader(v);
			sr.ReadLine();
			while (!sr.EndOfStream)
			{
				string[] seged = sr.ReadLine().Split(';');
				versenyzok.Add(new Versenyzo(int.Parse(seged[0]), seged[1], seged[2], int.Parse(seged[3])));
			}

			foreach (var item in versenyzok)
			{
				Console.WriteLine(item);
			}
		}

		private void F04()
		{
			Console.WriteLine($"4. feladat: A verenyzők átlagosan {(double)versenyzok.Sum(x => x.Nyeremeny) / versenyzok.Count} fontot keresetek.");
		}

		private void F05()
		{
			List<Versenyzo> kinai = versenyzok.Where(x => x.Orszag == "Kína").ToList();

			Versenyzo legjobbkinai = kinai.OrderByDescending(x => x.Nyeremeny).First();

			Console.WriteLine($"5. feladat: A legjobban kereső kínai:\n\tHelyezés: {legjobbkinai.Helyezes}\n\tNév: {legjobbkinai.Nev}\n\tOrszág: {legjobbkinai.Orszag}\n\t{legjobbkinai.Nyeremeny}");
		}

		private bool F06()
		{
			return versenyzok.Where(x => x.Orszag == "norvég") != null;

		}

		private void F07()
		{
			Dictionary<string, int> orszagok = new Dictionary<string, int>();
			foreach(var item in versenyzok)
			{
				if(!orszagok.ContainsKey(item.Orszag))
				{
					orszagok.Add(item.Orszag, 0);
				}
				orszagok[item.Orszag]++;
			}

			foreach(var item in orszagok)
			{
				if(item.Value > 4)
				{
					Console.WriteLine($"{item.Key} - {item.Value} fő");
				}
			}
		}
	} 
}

