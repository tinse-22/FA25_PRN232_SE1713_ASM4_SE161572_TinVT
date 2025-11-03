using System.Runtime.Serialization;

namespace OEMEVWMS.SOAPUI.TinVT.Models
{
    [DataContract]
    public class PartItemDto
    {
        [DataMember]
        public int PartItemTinVtid { get; set; }

        [DataMember]
        public int PartTypeTinVtid { get; set; }

        [DataMember]
        public string? PartCode { get; set; }

        [DataMember]
        public string? PartName { get; set; }

        [DataMember]
        public string? SerialNumber { get; set; }

        [DataMember]
        public string? Supplier { get; set; }

        [DataMember]
        public decimal? UnitPrice { get; set; }

        [DataMember]
        public int StockQuantity { get; set; }

        [DataMember]
        public int WarrantyMonths { get; set; }

        [DataMember]
        public DateTime? ManufacturedAt { get; set; }

        [DataMember]
        public bool IsActive { get; set; }

        [DataMember]
        public bool IsObsolete { get; set; }

        [DataMember]
        public DateTime CreatedAtUtc { get; set; }

        [DataMember]
        public string? Notes { get; set; }

        [DataMember]
        public string? PartTypeName { get; set; }
    }
}
