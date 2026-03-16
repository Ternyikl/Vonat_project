using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vonat_project
{
	internal class Vonat
	{
		private List<Kocsi> kocsiLista;
		private Mozdony mozdony;
		private Kalauz kalauz;
		private List<string> megallok;

		public Vonat( Mozdony mozdony, Kalauz kalauz, List<string> megallok)
		{
			this.kocsiLista = new List<Kocsi>();
			this.mozdony = mozdony;
			this.kalauz = kalauz;
			this.megallok = megallok;
		}

		public List<string> Megallok { get => megallok; set => megallok = value; }
		internal List<Kocsi> KocsiLista { get => kocsiLista; set => kocsiLista = value; }
		internal Mozdony Mozdony { get => mozdony; set => mozdony = value; }
		internal Kalauz Kalauz { get => kalauz; set => kalauz = value; }

		public void KocsiCsatol(Kocsi k)
		{
			if(mozdony.Terhelhetoseg > kocsiLista.Count)
			{
				kocsiLista.Add(k);
			}
		}

		public void Felszall(Utas u, int kocsiszam)
		{
			foreach (var item in kocsiLista)
			{
				if(item.KocsiSzam == kocsiszam)
				{
					item.Felszall(u);
				}
			}
		}

		public void Utasoklitazasa()
		{
			foreach (var item in kocsiLista)
			{
				Console.WriteLine(item);
			}
		}
	}
}
