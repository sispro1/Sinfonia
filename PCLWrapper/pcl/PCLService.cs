using PCLWrapper.pcl.device;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;


namespace PCLWrapper.pcl
{
    public class PCLService
    {
        //PCL import DLL
        [DllImport("iPos2.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int iniciaTransaction(string Amount, string strID, string Resultado);

        //PCL import DLL
        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool startPclService();

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool stopPclService();

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool enableDebugLog(bool enableLog);

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool serverStatus([MarshalAs(UnmanagedType.LPStr)] StringBuilder result);

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool doUpdate(ref UInt32 result);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class tms_ssl_parameter_t
        {
            public uint nb_ssl_profile;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 240)]
            public string ssl_profiles;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 12)]
            public string current_ssl_profile;
        }

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern bool readTMSParam(StringBuilder addr, uint addrSize, StringBuilder port, uint portSize, StringBuilder identifier, uint identifierSize, [In, Out] tms_ssl_parameter_t ssl_profiles, StringBuilder result);

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern bool tmsWriteParam(string addr, string port, string identifier, string ssl_profile, string result);


        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern bool getFullSerialNumber(StringBuilder fullSN, UInt32 fullSNSize);

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int addDynamicBridge(int port, int direction);

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern ITransactionIn create_itransactionin();


        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern ITransactionOut create_itransactionout();


        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern bool doTransactionEx(ITransactionIn transactionReq, ITransactionOut transactionResp,int nApplicationNumber,string inBuffer,long inBufferSize,string outBuffer,long outBufferSize);

        [DllImport("PCLService.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern bool doTransaction(ITransactionIn transactionReq, ITransactionOut transactionResp);

        //USB
        [DllImport("PclUtilities.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        static extern int getUSBDevices([In, Out] USB_COMPANION_INFO pCompanions, ref int pdwSize, ref int pdwEntries);

        [DllImport("PclUtilities.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        public static extern bool activateUSBDevice(string pCom);

        //Bluetooth
        [DllImport("PclUtilities.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        static extern int getPairedDevices([In, Out] BLUETOOTH_COMPANION_INFO pCompanions, ref int pdwSize, ref int pdwEntries);

        [DllImport("PclUtilities.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        public static extern bool activateBTCompanion(string pCom);

        // RS232
        [DllImport("PclUtilities.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        static extern int getRS232Devices([In, Out] USB_COMPANION_INFO pCompanion, ref int pdwSize, ref int pdwEntries);

        //IP
        [DllImport("PclUtilities.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        static extern int getIPDevices([In, Out] IP_COMPANION_INFO pCompanions, ref int pdwSize, ref int pdwEntries);

        [DllImport("PclUtilities.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto)]
        static extern bool activateIPDevice(IP_COMPANION_INFO pIPDevice);

        public static Dictionary<string, USBDevice> GetUSBDevices()
        {
            USB_COMPANION_INFO compInfoUSB = new USB_COMPANION_INFO();
            var lUsbDevices = new Dictionary<string, USBDevice>();
            int pdwEntries = 0;

            int pdwSize = Marshal.SizeOf(typeof(USB_COMPANION_INFO)) * 2; //528;
            int result = getUSBDevices(compInfoUSB, ref pdwSize, ref pdwEntries);

            if (pdwEntries > 0)
            {
                for (int i = 0; i < pdwEntries; i++)
                {
                    if (string.IsNullOrEmpty(compInfoUSB.szName) || string.IsNullOrWhiteSpace(compInfoUSB.szName))
                        continue;
                    
                    USBDevice lDevice = new USBDevice
                    {
                        Port = compInfoUSB.szPort,
                        Name = compInfoUSB.szName,
                        Activated = compInfoUSB.fActivated
                    };
                    
                    lUsbDevices.Add(lDevice.Id, lDevice);
                }
            }

            return lUsbDevices;
        }

        public static Dictionary<string, RS232Device> GetRS232Devices()
        {
            USB_COMPANION_INFO compInfoRS232 = new USB_COMPANION_INFO();
            var lRs232Devices = new Dictionary<string, RS232Device>();
            int pdwEntries = 0;

            int pdwSize = Marshal.SizeOf(typeof(USB_COMPANION_INFO)); //528;
            int result = getRS232Devices(compInfoRS232, ref pdwSize, ref pdwEntries);

            if (pdwEntries > 0)
            {
                for (int i = 0; i < pdwEntries; i++)
                {
                    RS232Device lDevice = new RS232Device
                    {
                        Port = compInfoRS232.szPort,
                        Name = compInfoRS232.szName,
                        Activated = compInfoRS232.fActivated
                    };

                    lRs232Devices.Add(lDevice.Id, lDevice);
                }
            }

            return lRs232Devices;
        }

        public static Dictionary<string, BluetoothDevice> GetPairedDevices()
        {
            BLUETOOTH_COMPANION_INFO[] compInfoBT = new BLUETOOTH_COMPANION_INFO[1];
            compInfoBT[0] = new BLUETOOTH_COMPANION_INFO();
            var lBluetoothDevices = new Dictionary<string, BluetoothDevice>();
            int pdwEntries = 0;

            int pdwSize = Marshal.SizeOf(typeof(BLUETOOTH_COMPANION_INFO)); //528;
            int result = getPairedDevices(compInfoBT[0], ref pdwSize, ref pdwEntries);

            if (pdwEntries > 0)
            {
                for (int i = 0; i < pdwEntries; i++)
                {
                    BluetoothDevice lDevice = new BluetoothDevice 
                    {
                        Address = compInfoBT[i].Address,
                        Name = compInfoBT[i].szName,
                        Activated = compInfoBT[i].fActivated
                    };

                    lBluetoothDevices.Add(lDevice.Id, lDevice);
                }
            }

            return lBluetoothDevices;
        }

        public static Dictionary<string, NetworkDevice> GetIPDevices()
        {
            IP_COMPANION_INFO compInfoIP = new IP_COMPANION_INFO();
            var lNetworkDevices = new Dictionary<string, NetworkDevice>();
            int pdwEntries = 0;

            int pdwSize = Marshal.SizeOf(typeof(IP_COMPANION_INFO)); //528;
            for (int lIndex = 0; lIndex < 5; lIndex++)
            {
                int result = getIPDevices(compInfoIP, ref pdwSize, ref pdwEntries);
                if (pdwEntries > 0)
                {
                    for (int i = 0; i < pdwEntries; i++)
                    {
                        if (string.IsNullOrEmpty(compInfoIP.szName) || string.IsNullOrWhiteSpace(compInfoIP.szName))
                            continue;

                        var lDevice = new NetworkDevice
                        {
                            Address = compInfoIP.Address,
                            AdressMAC = compInfoIP.AdressMAC,
                            Name = compInfoIP.szName,
                            Activated = compInfoIP.fActivated,
                            UseSsl = compInfoIP.bUseSsl,
                            data = compInfoIP
                        };

                        if (!lNetworkDevices.ContainsKey(lDevice.Id))
                        {
                            lNetworkDevices.Add(lDevice.Id, lDevice);
                        }
                    }
                }

                Thread.Sleep(500);
            }

            return lNetworkDevices;
        }

        public static Dictionary<string, PCLDevice> GetConnectedDevices()
        {
            var lConnectedDevices = new Dictionary<string, PCLDevice>();

            foreach (var device in GetRS232Devices()) {
                lConnectedDevices.Add(device.Key, device.Value);
            }

            foreach (var device in GetUSBDevices())
            {
                lConnectedDevices.Add(device.Key, device.Value);
            }

            foreach (var device in GetPairedDevices())
            {
                lConnectedDevices.Add(device.Key, device.Value);
            }

            foreach (var device in GetIPDevices())
            {
                lConnectedDevices.Add(device.Key, device.Value);
            }

            return lConnectedDevices;
        }

        public static PCLDevice GetSelectedDevice()
        {
            var lDevices = GetConnectedDevices();
            if (lDevices == null || lDevices.Count() < 1)
                return null;

            var lDevice = lDevices.Where(p => p.Value.Activated);

            if (lDevice != null && lDevice.Count() > 0)
                return lDevice.ElementAt(0).Value;

            return null;
        }

        public static bool ActivateIPDevice(NetworkDevice pDevice)
        {
            return activateIPDevice(pDevice.data);
        }
    }
}
