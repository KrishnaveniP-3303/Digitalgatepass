using System.ComponentModel.DataAnnotations.Schema;
using Digitalgatepass.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Digitalgatepass.web.Models
{
    public class SecurityViewModel
    {
        public int TotalApproved { get; set; }
        public int TotalExited { get; set; }
        public List<PermissionReq> ApprovedRequests { get; set; }
    }
}
