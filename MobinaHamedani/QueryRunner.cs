using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq.Cmd
{
    public abstract class QueryRunner
    {
        protected readonly ProductRepository Repository = new();
        public abstract void Run();
        protected void Print<Product>(Product product)
        {
            Console.WriteLine(product);
        }
        protected void PrintAll<Product>(IEnumerable<Product> products)
        {
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
        }
    }
}
