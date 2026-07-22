
using DummyAPI.Models;

namespace DummyAPI.Services;

public interface IDataService
{
    List<DataItem> GetData();
}