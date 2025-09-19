using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public interface IProductService
    {

        public IEnumerable<Product> GetCategory1Products();
        public Product GetMaxPriceProduct();
        public int GetTotalPrices();
        public IEnumerable<Product> GetOrderedProducts();
        public double GetAveragePrice();
      
    }
}
