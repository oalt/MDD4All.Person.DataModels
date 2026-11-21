using System.ComponentModel.DataAnnotations;

namespace MDD4All.Person.DataModels
{
    public class Address
    {
        [Display(Name = "DisplayName_Street", ResourceType = typeof(Resources.Address))]
        public string Street { get; set; } = "";

        [Display(Name = "DisplayName_HouseNumber", ResourceType = typeof(Resources.Address))]
        public string HouseNumber { get; set; } = "";

        [Display(Name = "DisplayName_PostalCode", ResourceType = typeof(Resources.Address))]
        public string PostalCode { get; set; } = "";

        [Display(Name = "DisplayName_City", ResourceType = typeof(Resources.Address))]
        public string City { get; set; } = "";

        
    }
}
