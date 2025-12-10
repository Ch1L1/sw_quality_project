using BusinessLayer.Services;
using BusinessLayer.Services.Interface;
using BusinessLayer.Services.Parsing;
using BusinessLayer.Services.Parsing.Interface;
using BusinessLayer.Util.Interfaces;
using BusinessLayer.Util;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer.DependencyInjection;

public static class BusinessLayerRegistrator
{
    public static IServiceCollection AddBusinessLayerServices(this IServiceCollection services)
    {
        services.AddScoped<IReportFormatter, ReportToStringUtil>();
        services.AddTransient<IFundHoldingComparerService, FundHoldingComparerService>();
        services.AddTransient<IDatasetService, DatasetService>();
        services.AddTransient<IDatasetParser, CsvDatasetParser>();
        services.AddTransient<IDatasetReportHandler, DatasetReportHandler>();
        return services;
    }
}
