using Microsoft.Extensions.DependencyInjection;
using Invoice.Application.UseCases.Auth;
using Invoice.Application.UseCases.Invoices;

namespace Invoice.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateInvoiceUseCase>();
            services.AddScoped<LoginUseCase>();
            
            return services;
        }
    }
}
