using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Licencia.Security
{
    internal class MachineSignature
    {
        public Guid id { get; set; }
        public MachineInfo MachineInfo { get; private set; }
        public DateTime SignDate { get; private set; }
        public DateTime ExpirationDate { get; private set; }
        internal MachineSignature(Guid id, MachineInfo machineInfo, DateTime signDate, DateTime expirationDate)
        {
            this.id = id;
            this.MachineInfo = machineInfo;
            this.SignDate = signDate;
            this.ExpirationDate = expirationDate;
        }
        public override String ToString()
        {
            return String.Format("{0}|{1}|{2}|{3}", this.id,
                                                   this.SignDate.ToString("dd/MM/yyyy"),
                                                   this.ExpirationDate.ToString("dd/MM/yyyy"),
                                                   this.MachineInfo);
        }
        public static MachineSignature CrearDesdeCadena(string cadena)
        {
            string[] args = cadena.Split('|');
            return new MachineSignature(
                id: Guid.Parse(args[0]),
                signDate: DateTime.ParseExact(args[1], "dd/MM/yyyy", null),
                expirationDate: DateTime.ParseExact(args[2], "dd/MM/yyyy", null),
                machineInfo: MachineInfo.DesdeCadena(args[3])
            );
        }
    }
}
