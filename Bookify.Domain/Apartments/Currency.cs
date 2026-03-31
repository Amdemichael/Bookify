using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Domain.Apartments
{
    public record Currency
    {
        internal static readonly Currency None = new("NONE");
        public static Currency USD => new("USD");
        public static Currency ETB => new("ETB");
        private Currency(string code) => Code = code;
        public string Code { get; init; }

        public static Currency FromCode(string code)
        {
            return All.FirstOrDefault(c => c.Code == code) ?? 
                throw new ArgumentException($"Invalid currency code: {code}");
        }

        public static readonly IReadOnlyCollection<Currency> All = new[] 
        { 
            USD, 
            ETB 
        };
    }
}
