using System.Collections.Generic;

namespace Domain.Entities
{
    public class Region
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!;

        public int CountryId { get; private set; }
        public virtual Country? Country { get; private set; }

        public virtual ICollection<City>? Cities { get; private set; }

        private Region() { }
    }
}
