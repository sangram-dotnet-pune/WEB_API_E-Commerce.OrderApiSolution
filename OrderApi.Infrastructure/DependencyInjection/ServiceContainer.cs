using eCommerce.SharedLibrary.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderApi.Application.Interface;
using OrderApi.Application.Service;
using OrderApi.Infrastructure.Data;
using OrderApi.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderApi.Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {

        public static IServiceCollection AddInfrastructureService(this IServiceCollection services,IConfiguration config)
        {
            SharedServiceContainer.AddSharedServices<OrderDbContext>(services, config, config["Myserilog:FileName"]!);

            services.AddScoped<IOrder, OrderRepository>();

            return services;
        }


        public static IApplicationBuilder UseInfrastructurePolicy(this IApplicationBuilder app) {

            SharedServiceContainer.useSharedPolicies(app);
            return app;
        }
    }
}
