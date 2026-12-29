using Microsoft.Extensions.DependencyInjection;

namespace RolandK.MediaGallery.Views;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        return services
            .AddTransient<HomeViewModel>();
    }
}