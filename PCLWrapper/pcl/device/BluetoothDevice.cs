using System.Runtime.InteropServices;

namespace PCLWrapper.pcl.device
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    internal class BLUETOOTH_COMPANION_INFO
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PCLConstants.ADDRESS_SIZE)]
        public string Address;             //COM
        public bool fActivated;         //  Device connected/in use
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PCLConstants.MAX_NAME_SIZE)]
        public string szName;             //COM
    }

    public class BluetoothDevice : PCLDevice
    {
        public string Address { get; set; }
        public string Name { get; set; }
        public bool Activated { get; set; }
        public string Id => Address;
    }
}
