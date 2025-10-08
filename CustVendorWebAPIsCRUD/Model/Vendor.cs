using System.ComponentModel.DataAnnotations;

namespace CustVendorWebAPIsCRUD.Model
{
    public class Vendor
    {
        [Key]
        public int VendorId { get; set; }

        public string VendorName { get; set; }

        public string CompanyName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

    }


}
