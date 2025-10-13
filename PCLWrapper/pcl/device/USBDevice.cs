using System.Runtime.InteropServices;

namespace PCLWrapper.pcl.device
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    internal class USB_COMPANION_INFO
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PCLConstants.PORT_SIZE)]
        public string szPort;             //COM
        public bool fActivated;         //  Device connected/in use
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = PCLConstants.MAX_NAME_SIZE)]
        public string szName;             //COM
    }

    public class USBDevice : PCLDevice
    {
        public string Port { get; set; }
        public string Name { get; set; }
        public bool Activated { get; set; }
        public string Id => Port;
    }



    public class ITransactionIn
    {
        public string setAmount { get; set; }
        public string setCurrencyCode { get; set; }
        public bool getUserData1 { get; set; }
    }


    public class ITransactionOut
    {
        public string getC3Error { get; set; }
        public string getUserData1 { get; set; }
        public bool getPrivateData { get; set; }
    }
}
