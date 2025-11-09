using BusinessLogic.ClassLogic;
using Data;
using Data.Context;
using IBusinessLogic;
using IData;
using Microsoft.Extensions.DependencyInjection;

namespace Factory
{
    public class ServicesFactory
    {
        public readonly IServiceCollection serviceCollection;

        public ServicesFactory(IServiceCollection servicesCollection)
        {
            this.serviceCollection = servicesCollection;
        }
        public void RegisterServices()
        {
            serviceCollection.AddScoped<IBusinessLogic.IUserLogic, UserLogic>();

            serviceCollection.AddDbContext<ECommerceContext>();

            serviceCollection.AddScoped<IUserData, UserData>();
            serviceCollection.AddScoped<IUserSessionData, UserSessionData>();
            serviceCollection.AddScoped<IProductData, ProductData>();
            serviceCollection.AddScoped<IPurchaseData, PurchaseData>();

            serviceCollection.AddScoped<IUserLogic, UserLogic>();
            serviceCollection.AddScoped<IProductLogic, ProductLogic>();
            serviceCollection.AddScoped<IPurchaseLogic, PurchaseLogic>();


            serviceCollection.AddCors(options =>
            {
                options.AddPolicy("AllowAnyOrigin", builder =>
                {
                    builder.AllowAnyOrigin()
                    .AllowAnyHeader()
                     .AllowAnyMethod();
                });
            });
        }
    }
}
