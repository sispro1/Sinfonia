using System.Runtime.InteropServices;

namespace PCLWrapper.pcl.device
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    internal class IP_COMPANION_INFO
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PCLConstants.ADDRESS_IP_SIZE)]
        public string Address;              //IP adresse used by the terminal
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PCLConstants.ADDRESS_IP_SIZE)]
        public string AdressMAC;            //MAC adresse of the terminal
        public bool fActivated;             //Device connected/in use
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PCLConstants.MAX_NAME_SIZE)]
        public string szName;               //Name of the terminal 
        public bool bUseSsl;                //Boolean to use ssl connection
    }

    public class NetworkDevice : PCLDevice
    {
        internal IP_COMPANION_INFO data { get; set; }
        public string Address { get; set; }
        public string AdressMAC { get; set; }
        public bool Activated { get; set; }
        public string Name { get; set; }
        public bool UseSsl { get; set; }
        public string Id => Address;
    }
}
