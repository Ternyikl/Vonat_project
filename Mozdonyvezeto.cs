using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vonat_project
{
	internal class Mozdonyvezeto
	{
		private string nev;
		private string utvonalEngedely;

		public Mozdonyvezeto(string nev, string utvonalEngedely)
		{
			this.nev = nev;
			this.utvonalEngedely = utvonalEngedely;
		}

		public string Nev { get => nev; set => nev = value; }
		public string UtvonalEngedely { get => utvonalEngedely; set => utvonalEngedely = value; }

		public override string ToString()
		{
			return $"{this.nev}, engedélye: {this.utvonalEngedely}";
		}
	}
}
