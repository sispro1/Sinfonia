using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Core.Exceptions
{
    [Serializable]
    public class DatabaseExtensionException : Exception
    {
        public string QueryInformation { get; protected set; }

        public DatabaseExtensionException() : base() { }
        public DatabaseExtensionException(string message) : base(message) { }
        public DatabaseExtensionException(string message, string queryInformation)
            : base(message)
        {
            QueryInformation = queryInformation;
        }
        public DatabaseExtensionException(string message, Exception innerException) : base(message, innerException) { }
        public DatabaseExtensionException(string message, string queryInformation, Exception innerException)
            : base(message, innerException)
        {
            QueryInformation = queryInformation;
        }
        public DatabaseExtensionException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            if (info != null)
            {
                this.QueryInformation = info.GetString("QueryInformation");
            }
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            if (info != null)
            {
                info.AddValue("QueryInformation", QueryInformation);
            }
        }
    }
}
