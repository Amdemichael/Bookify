using Bookify.Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Domain.Apartments
{
    public sealed class Apartment : Entity
    {
        public Apartment(Guid id) : base(id)
        {
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public Address Address { get; private set; }
        public decimal PriceAmount { get; set; }
        public string PriceCurrency { get; set; }
        public decimal CleaningFeeAmount { get; set; }
        public string CleaningFeeCurrency { get; set; }
        public DateTime? LastBookedOnUtc { get; set; }
        public List<Amenity> Anemities { get; set; } = new();

    }
}
