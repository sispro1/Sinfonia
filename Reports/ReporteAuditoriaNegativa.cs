using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Reports
{
	public class ReporteAuditoriaNegativa
	{
		public string Revisor { get; set; }
		public string Auditor { get; set; }
		public List<FamiliasAuditoria> Familias { get; set; }
		public Decimal TotalDiferencias { get; set; }
		public int IdSucursal { get; set; }
		public string NombreSucursal { get; set; }
		public DateTime FechaAplicacion { get; set; }
	}
}
