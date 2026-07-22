using DummyAPI.Models;
namespace DummyAPI.Repositories;

public class DataRepository : IDataRepository
{
    public List<DataItem> GetAll()
    {
        return new List<DataItem>
        {
            new DataItem
            {
                Id = 1,
                Name ="Laptop",
                Description = "Gaming Laptop"
            },
             new DataItem
            {
                Id = 2,
                Name = "Phone",
                Description = "Smartphone Device"
            },

            new DataItem
            {
                Id = 3,
                Name = "Tablet",
                Description = "Android Tablet"
            }
        };
    }
}