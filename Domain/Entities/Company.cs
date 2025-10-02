using System;
using System.Collections.Generic;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Company
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string UkNiu { get; private set; } = null!;
        public string Address { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public int? CityId { get; private set; }
        public virtual City? City { get; private set; }

        public virtual ICollection<Branch>? Branches { get; private set; }

        private Company() { }
    }
}
