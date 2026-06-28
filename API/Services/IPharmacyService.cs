using ABCPharmacyWebapi.Dtos;

namespace ABCPharmacyWebapi;

public interface IPharmacyService
{
    public Task<int> AddMedicineDetailsAsync(MedicineCreateDto medicine);
    public Task<MedicineResponseDto> GetMedicineDetailsAsync(int medicineId);
    public Task<MedicineResponseDto[]> GetAllMedicineDetailsAsync(int lastId = 0, int rowCount = 1);
    public Task<bool> UpdateMedicineDetailsAsync(MedicineUpdateDto medicine);
    public Task<bool> RemoveMedicineDetailsAsync(int medicineId);
}