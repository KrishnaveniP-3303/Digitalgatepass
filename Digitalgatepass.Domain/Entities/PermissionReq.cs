using System.ComponentModel.DataAnnotations.Schema;

namespace Digitalgatepass.Domain.Entities
{
    public class PermissionReq
    {
        public int Id { get; set; }
        public int StaffId { get; set; }

        [ForeignKey("StaffId")]
        public OfficeUser? Staff { get; set; }
        public string? Reason { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan OutTime { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public DateTime RequestedAt { get; set; } = DateTime.Now;
        public DateTime? ApprovedAt { get; set; }

        public int OfficeUserId { get; set; } // FK to OfficeUser table
        public OfficeUser OfficeUser { get; set; }

        public int ManagerId { get; set; }
        public DateTime? ExitedAt { get; set; }
    }
}
