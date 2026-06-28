using ABCPharmacyWebapi.Models;

namespace ABCPharmacyWebapi.Data;

public interface IPharmacyRepository
{
    public Task<int> AddAsync(Medicine medicine);
    public Task<Medicine> GetByIdAsync(int id);
    public Task<IEnumerable<Medicine>> GetAllAsync();
    public Task<bool> DeleteAsync(int id);
    public Task<bool> UpdateAsync(Medicine medicine);
}