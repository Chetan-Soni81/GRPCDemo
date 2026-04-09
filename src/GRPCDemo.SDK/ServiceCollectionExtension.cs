using Microsoft.Extensions.DependencyInjection;
using GRPCDemo.Server;

namespace GRPCDemo.SDK
{
    public static class ServiceCollectionExtension
    {
        public static void AddGrpcClient(this IServiceCollection services)
        {
            services.AddGrpcClient<Greeter.GreeterClient>(options =>
                {
                    options.Address = new Uri("https://localhost:7077");
                });

            services.AddScoped<IGreeterGrpcService, GreeterGrpcService>();
        }
    }
}
