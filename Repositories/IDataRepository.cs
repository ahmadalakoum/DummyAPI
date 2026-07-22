using DummyAPI.Models;
namespace DummyAPI.Repositories;
public interface IDataRepository
{
    List<DataItem> GetAll();
}