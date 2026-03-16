using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vonat_project
{
	internal class Kalauz
	{
		private string nev;
		private int buntetesiHajlandosag; //max 10, minél nagyobb annál nagyobb esély

		public Kalauz(string nev, int buntetesiHajlandosag)
		{
			this.nev = nev;
			this.buntetesiHajlandosag = buntetesiHajlandosag;
		}

		public string Nev { get => nev; set => nev = value; }
		public int BuntetesiHajlandosag { get => buntetesiHajlandosag; set => buntetesiHajlandosag = value; }

		public override string ToString()
		{
			return $"{this.nev} büntetési hajlandoság: {this.buntetesiHajlandosag}";

		}
	}
}
