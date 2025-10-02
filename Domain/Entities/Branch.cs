using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Branch
    {
        public int Id { get; private set; }
        public string  Numbercomercial{ get; private set; } = null!;
        public string Address { get; private set; } = null!;

        public string Email { get; private set; } = null!;

        public string ContactName { get; private set; } = null!;
        public string Phone { get; private set; } = null!;

        public int CityId { get; private set; }
        public virtual City? City { get; private set; }

        public int CompanyId { get; private set; }
        public virtual Company? Company { get; private set; }

        private Branch() { }
    }
}
