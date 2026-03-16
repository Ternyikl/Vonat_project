using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vonat_project
{
	internal class Mozdony
	{
		private Mozdonyvezeto mozdonyVezeto;
		private int terhelhetoseg;

		public Mozdony(Mozdonyvezeto mozdonyVezeto, int terhelhetoseg)
		{
			this.mozdonyVezeto = mozdonyVezeto;
			this.terhelhetoseg = terhelhetoseg;
		}

		public int Terhelhetoseg { get => terhelhetoseg; set => terhelhetoseg = value; }
		internal Mozdonyvezeto MozdonyVezeto { get => mozdonyVezeto; set => mozdonyVezeto = value; }

		public override string ToString()
		{
			return $"{this.mozdonyVezeto}, {this.terhelhetoseg}";
		}
	}
}
