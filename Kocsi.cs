using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vonat_project
{
	internal class Kocsi
	{
		private int kocsiSzam;
		private int maxUtasSzam;
		private List<Utas> utasLista;

		public Kocsi(int kocsiSzam, int maxUtasSzam)
		{
			this.kocsiSzam = kocsiSzam;
			this.maxUtasSzam = maxUtasSzam;
			this.utasLista = new List<Utas>();
		}

		public int MaxUtasSzam { get => maxUtasSzam; set => maxUtasSzam = value; }
		public List<Utas> UtasLista { get => utasLista; set => utasLista = value; }

		public int UtasSzam{ get => utasLista.Count; }
		public int KocsiSzam { get => kocsiSzam; set => kocsiSzam = value; }

		public void Felszall(Utas utas)
		{
			if(UtasSzam <  maxUtasSzam)
			{
				this.utasLista.Add(utas);
				Console.WriteLine($"{utas.Nev} felszállt!");
			}
			else
			{
				Console.WriteLine("Nincs több hely a kocsiban");
			}
		}

		public Utas Leszall(string nev)
		{
			Utas s = null;
			foreach (var item in utasLista)
			{
				if(nev == item.Nev)
				{
					s = item;
				}
			}

			utasLista.Remove(s);

			return s;
		}

		public string Utasoklistazas()
		{
			string s = $"{this.kocsiSzam}: \n";

			foreach (var item in utasLista)
			{
				s += $"\t{item}\n";
			}

			return s;
		}
	}
}
