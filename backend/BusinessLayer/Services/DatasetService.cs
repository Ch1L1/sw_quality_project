using AutoMapper;
using BusinessLayer.Models;
using BusinessLayer.Services.Interface;
using BusinessLayer.Services.Parsing.Interface;
using DAL.UoW;

namespace BusinessLayer.Services;

public class DatasetService : IDatasetService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IDatasetParser _datasetParser;

    public DatasetService(IUnitOfWork unitOfWork, IMapper mapper, IDatasetParser datasetParser)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _datasetParser = datasetParser;
    }

    public async Task<DatasetDTO> GetByIdWithNestedEntities(Guid datasetId)
    {
        var dataset = await _unitOfWork.Datasets.GetByIdWithNestedEntities(datasetId);

        return _mapper.Map<DatasetDTO>(dataset);
    }
    public async Task<IEnumerable<DatasetDTO>> GetAllDatasets()
    {
        var datesets = await _unitOfWork.Datasets.GetAll();

        return _mapper.Map<IEnumerable<DatasetDTO>>(datesets);
    }

    public async Task<Guid> Insert(string dataset)
    {
        var parsedDataset = _datasetParser.Parse(dataset);

        var companies = await _unitOfWork.Companies.GetAll();
        var companiesDict = companies.ToDictionary(comp => comp.Name);

        // fill company ids/insert new companies
        foreach (var holding in parsedDataset.Holdings)
        {
            if (companiesDict.ContainsKey(holding.Company!.Name))
            {
                holding.Company = companiesDict[holding.Company.Name];
                holding.CompanyId = companiesDict[holding.Company.Name].Id;
                continue;
            }
            holding.Company = await _unitOfWork.Companies.Add(holding.Company);
            holding.CompanyId = holding.Company!.Id;
        }

        var newDataset = await _unitOfWork.Datasets.Add(parsedDataset);
        return newDataset.Id;
    }

    public async Task<Guid?> GetLatestDatasetId()
    {
        var latestDataset = await _unitOfWork.Datasets.GetLatestDataset();
        return latestDataset?.Id;
    }
}
