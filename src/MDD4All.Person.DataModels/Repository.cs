using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MDD4All.Person.DataModels
{
    [Display(Name = "DisplayName_Repository", ResourceType = typeof(Resources.Repository))]
    public class Repository
    {
        [Display(Name = "DisplayName_Persons", ResourceType = typeof(Resources.Repository))]
        public List<Person> Persons { get; set; } = new List<Person>();
    }
}
