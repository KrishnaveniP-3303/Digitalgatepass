using System.ComponentModel.DataAnnotations.Schema;

namespace Digitalgatepass.Domain.Entities
{
    public class OfficeUser
    {
        public int Id { get; set; }
        public int BioId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }

        public byte[]? PhotoBlob { get; set; }

        public int ManagerId { get; set; }
        public OfficeStaff? Manager { get; set; } // Navigation
            public ICollection<PermissionReq>? PermissionRequests { get; set; }
    }
}
