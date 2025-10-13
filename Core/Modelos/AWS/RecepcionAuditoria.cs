using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos.AWS
{
	public class RecepcionAuditoria
	{
		public long Estatus { get; set; }
		public string Msg { get; set; }
		public string ClaveSincronizacion { get; set; }
	}
}
