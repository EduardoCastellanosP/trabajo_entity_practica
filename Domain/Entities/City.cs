using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class City
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!;
        public int RegionId { get; private set; }
        public virtual Region? Region { get; private set; }

        public virtual ICollection<Branch>? Branches { get; private set; }
        
        public virtual ICollection<Company>? Companies { get; private set; }

        private City() { }
    }
}