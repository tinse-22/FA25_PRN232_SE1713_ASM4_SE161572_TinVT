using System.Runtime.Serialization;

namespace OEMEVWMS.SOAPUI.TinVT.Models
{
    [DataContract]
    public class ServiceResponse<T>
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string? Message { get; set; }

        [DataMember]
        public T? Data { get; set; }
    }
}
