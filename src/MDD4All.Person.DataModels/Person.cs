using System;
using System.ComponentModel.DataAnnotations;

namespace MDD4All.Person.DataModels
{
    public class Person
    {
        [Display(Name = "DisplayName_FirstName", ResourceType = typeof(Resources.Person))]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "DisplayName_LastName", ResourceType = typeof(Resources.Person))]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "DisplayName_Adress", ResourceType = typeof(Resources.Person))]
        public Address Address { get; set; } = new Address();

        [Display(Name = "DisplayName_DateOfBirth", ResourceType = typeof(Resources.Person))]
        public DateTime DateOfBirth { get; set; }

        [Display(Name = "DisplayName_Description", ResourceType = typeof(Resources.Person))]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        public string[] Test { get; set; }
    }
}
