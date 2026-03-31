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
        public Apartment(
            Guid id,
            Name name,
            Description description,
            Address address,
            Money price,
            Money clearingFee,
            List<Amenity> aminities) : base(id)
        {
            Name = name;
            Description = description;
            Address = address;
            Price = price;
            CleaningFee = clearingFee;
            Anemities = aminities;
        }
        {
        }
        public Name Name { get; set; }
        public Description Description { get; set; }
        public Address Address { get; private set; }
        public Money Price { get; private set; }
        public Money CleaningFee { get; private set; }
        public DateTime? LastBookedOnUtc { get; set; }
        public List<Amenity> Anemities { get; set; } = new();

    }
}
