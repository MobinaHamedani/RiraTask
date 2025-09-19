using Application;
using Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Service.Services;
class Program
{
    static void Main(string[] args)
    {
        var services =new ServiceCollection();
        services.AddSingleton<IProductService, ProductService>();
        services.AddSingleton<IProductRepository, ProductRepository>();
        services.AddSingleton<Controller>();
        services.AddSingleton<ProductService>();
      

 
        var serviceProvider= services.BuildServiceProvider();
        var service = serviceProvider.GetRequiredService<Controller>();
        service.Run();

    }
}

