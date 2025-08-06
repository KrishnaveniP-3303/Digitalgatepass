using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Digitalgatepass.web.Models
{
    public class UserViewModel
    {
        public int Id { get; set; }
        public int BioId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }

        public int ManagerId { get; set; } // This is important
        public List<SelectListItem> ManagerList { get; set; } = new List<SelectListItem>();
        public IFormFile PhotoFile { get; set; }
    }
}
