using Data.Models;
using Data.Models.Enums;
using Data.Repositories;


namespace Service.Services
{
    public class ProductService : IProductService


    {
        private readonly IEnumerable<Product> _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository.getAllProducts();
        }



        public IEnumerable<Product> GetCategory1Products()
        {
            return _productRepository.Where(IsCategory1);//چک میشه که آیا در کتگوری 1 هست یا نه 

        }

        public Product GetMaxPriceProduct()
        {
           
            return _productRepository.OrderByDescending(p => p.Price).FirstOrDefault();//بر اساس قیمت به صورت نزولی مرتب میشه و اولین داده ریترن میشه 
                                                                                    //از متد maxاستفاده نکردم چون  فقط قیمت رو ریترن میکرد نه محصول رو 
            
        }


        public int GetTotalPrices()
        {
            
            return _productRepository.Sum(p => p.Price);//جمع قیمت ها محاسبه میشه

        }


        public IEnumerable<Product> GetOrderedProducts()
        {
            
            return _productRepository.OrderBy(p => p.Category);//گروه بندی بر اساس دسته بندی

        }

        public double GetAveragePrice()
        {
           
            return _productRepository.Average(p => p.Price);//میانیگن قیمت ها ریترن میشه

        }
        private static bool IsCategory1(Product product)
        {

            return product.Category == Categories.Category1;

        }
    }
}