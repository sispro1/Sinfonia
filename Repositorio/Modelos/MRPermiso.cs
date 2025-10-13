using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repositorio.Modelos
{
    internal class MRPermiso
    {

        internal MRPermiso(string _rolID, string _moduloID, string _permisoID) {
            this.rolID = _rolID;
            this.moduloID = _moduloID;
            this.permisoID = _permisoID;
        }
        internal string rolID { get; private set; }
        internal string moduloID { get; private set; }
        internal string permisoID { get; private set; }
    }
}
