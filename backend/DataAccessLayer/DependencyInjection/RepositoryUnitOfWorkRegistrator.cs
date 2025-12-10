using DAL.Repository;
using DAL.Repository.Interface;
using DAL.UoW;
using Microsoft.Extensions.DependencyInjection;

namespace DAL.DependencyInjection;

public static class RepositoryUnitOfWorkRegistrator
{
    public static IServiceCollection AddRepositoriesAndUnitOfWork(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IDatasetRepository, DatasetRepository>();
        services.AddScoped<IFundHoldingRepository, FundHoldingRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
