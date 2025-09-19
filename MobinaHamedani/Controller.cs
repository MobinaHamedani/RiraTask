
using Data.Models;
using Service.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace Application

{
    public class Controller 
    {
     
        private readonly IProductService _productService;
        public Controller(IProductService productService) { 

            _productService = productService;
        }

        public void Run() {
            var result1 = _productService.GetCategory1Products();
            Console.WriteLine("all products from category1:");
            PrintAll(result1.ToList());
            var result2 = _productService.GetMaxPriceProduct();

            Console.WriteLine($"product with Max price: {result2.Name} ");

            var result3 = _productService.GetTotalPrices();
            Console.WriteLine($"total price of all products: {result3}" );
           var result4= _productService.GetOrderedProducts();
            Console.WriteLine("grouping products by category:");
            PrintAll(result4.ToList());
           var result5= _productService.GetAveragePrice();
            Console.WriteLine($"average product prices: {result5}");
        }
        protected void PrintAll(List<Product> products) {

            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
        
        }


        

    }
   
       
 }

