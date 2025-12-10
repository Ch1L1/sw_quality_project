using DAL.Entities;

namespace BusinessLayer.Services.Parsing.Interface
{
    public interface IDatasetParser
    {
        Dataset Parse(string dataset);
    }
}
