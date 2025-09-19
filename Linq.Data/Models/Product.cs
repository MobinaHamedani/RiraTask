
using Data.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Product
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public Categories Category { get; set; }
        public int Price { get; set; }

        
        public override string ToString()
        {
            return $"{Id} {Name} {Category} {Price}";
        }

    }
}
