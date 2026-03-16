using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vonat_project
{
	internal class Program
	{
		static void Main(string[] args)
		{
			List<string> megallok = new List<string> 
			{	"Budapest", 
				"Ferihegy", 
				"Cegléd", 
				"Szolnok", 
				"Püspökladány", 
				"Hajdúszoboszló", 
				"Debrecen", 
				"Nyíregyháza", 
				"Kisvárad", 
				"Záhony" };

			Utas u1 = new Utas("János", 2, "Budapest", "Debrecen");
			Utas u2 = new Utas("Juliska", 2, "Budapest", "Szolnok");
			Utas u3 = new Utas("Barna", 2, "Budapest", "Záhony");
			Utas u4 = new Utas("Kata", 2, "Budapest", "Nyíregyháza");

			Console.WriteLine(u1);
			Console.WriteLine(u2);

			Kocsi k1 = new Kocsi(32, 1);
			Kocsi k2 = new Kocsi(32, 2);
			
			Console.WriteLine($"{k1.UtasSzam} utas ül a kocsiban");
			k1.Leszall(u2.Nev);
			Console.WriteLine($"{k1.UtasSzam} utas ül a kocsiban");

			Mozdonyvezeto mv1 = new Mozdonyvezeto("Gyuri", "Budapest-Záhony");
			Mozdony M43 = new Mozdony(mv1, 5);
			Console.WriteLine(M43);

			Kalauz ka1 = new Kalauz("Botond", 5);

			Vonat v1 = new Vonat(M43, ka1, megallok);
			v1.KocsiCsatol(k1);
			v1.KocsiCsatol(k2);

			v1.Felszall(u1, 1);
			v1.Felszall(u2, 1);
			v1.Felszall(u3, 2);
			v1.Felszall(u4, 2);

			v1.Utasoklitazasa();
		}
	}
}
