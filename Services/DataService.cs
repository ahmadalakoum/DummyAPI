using DummyAPI.Models;
using DummyAPI.Repositories;

namespace DummyAPI.Services;

public class DataService : IDataService
{
    private readonly IDataRepository repository;

    public DataService (IDataRepository repository)
    {
        this.repository = repository;
    }

    public List<DataItem> GetData()
    {
        return repository.GetAll();
    }
}