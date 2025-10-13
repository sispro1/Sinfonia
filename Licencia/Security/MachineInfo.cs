using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Licencia.Security
{
    internal class MachineInfo
    {
        private string _macAddress;
        public MachineInfo(string macAddress)
        {
            if (string.IsNullOrWhiteSpace(macAddress))
                throw new ArgumentNullException("macAddress");
            this._macAddress = macAddress;
        }
        public override String ToString()
        { return this._macAddress; }
        public static MachineInfo DesdeCadena(String cadena)
        { return new MachineInfo(cadena); }
    }
}
