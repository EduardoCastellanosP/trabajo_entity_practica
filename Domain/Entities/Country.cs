using System.Collections.Generic;

namespace Domain.Entities
{
    public class Country
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!;

        public virtual ICollection<Region>? Regions { get; private set; }

        private Country() { }
    }
}
