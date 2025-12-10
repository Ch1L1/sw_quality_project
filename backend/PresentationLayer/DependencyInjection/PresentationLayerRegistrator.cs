using BusinessLayer.Facade;
using Microsoft.Extensions.DependencyInjection;
using PresentationLayer.Facade.Interfaces;

namespace PresentationLayer.DependencyInjection;

public static class PresentationLayerRegistrator
{
    public static IServiceCollection AddPresentationLayer(this IServiceCollection services)
    {
        services.AddTransient<IDatasetFacade, DatasetFacade>();
        return services;
    }
}
