using ABCPharmacyWebapi.Models;
using LiteDB;

namespace ABCPharmacyWebapi.Data;

public class LiteDBPharmacyRepository : IPharmacyRepository
{
    private readonly ILiteDatabase _db;
    public const string collectionName = "Medicines";
    public LiteDBPharmacyRepository(ILiteDatabase db)
    {
        _db = db;
    }

    public async Task<int> AddAsync(Medicine medicine)
    {
        var collection = _db.GetCollection<Medicine>(collectionName);
        return await Task.Run(() => (int)collection.Insert(medicine));
    }

    public Task<bool> DeleteAsync(int id)
    {
        return Task.Run(() => _db.GetCollection<Medicine>(collectionName).Delete(id));
    }

    public Task<IEnumerable<Medicine>> GetAllAsync()
    {
        return Task.Run(() => _db.GetCollection<Medicine>(collectionName).FindAll());
    }

    public Task<Medicine> GetByIdAsync(int id)
    {
        return Task.Run(() => _db.GetCollection<Medicine>(collectionName).FindById(id));
    }

    public Task<bool> UpdateAsync(Medicine medicine)
    {
        var collection = _db.GetCollection<Medicine>(collectionName);
        return Task.Run(() => collection.Update(medicine));
    }
}