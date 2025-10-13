using System.Runtime.InteropServices;

namespace PCLWrapper.pcl.device
{
    public interface PCLDevice 
    {
        string Id { get; }
        string Name { get; }
        bool Activated { get; }
    }

    internal static class PCLConstants
    {
        public const int PORT_SIZE = 7;
        public const int ADDRESS_SIZE = 13;
        public const int MAX_NAME_SIZE = 248;
        public const int ADDRESS_IP_SIZE = 20;
    }
}
