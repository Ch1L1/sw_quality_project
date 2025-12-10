using BusinessLayer.Models;

namespace BusinessLayer.Util.Interfaces;

public interface IReportFormatter
{
    string Format(DifferenceDTO? difference, string recipient);
}