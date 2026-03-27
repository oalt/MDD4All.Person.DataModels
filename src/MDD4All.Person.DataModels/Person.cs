using System;

namespace MDD4All.Person.DataModels
{
    public class Person
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public Address Address { get; set; } = new Address();

        public DateTime DateOfBirth { get; set; }
    }
}
