
using ABCPharmacyWebapi.Data;
using ABCPharmacyWebapi.Dtos;
using ABCPharmacyWebapi.Models;
using AutoMapper;

namespace ABCPharmacyWebapi;

public class PharmacyService : IPharmacyService
{
    private readonly IPharmacyRepository _pharmacyRepository;
    private readonly IMapper _mapper;
    public PharmacyService(IPharmacyRepository pharmacyRepository, IMapper mapper)
    {
        _pharmacyRepository = pharmacyRepository;
        _mapper = mapper;
    }

    public Task<int> AddMedicineDetailsAsync(MedicineCreateDto medicine)
    {
        var medicineEntity = _mapper.Map<Medicine>(medicine);
        return _pharmacyRepository.AddAsync(medicineEntity);
    }

    public async Task<MedicineResponseDto[]> GetAllMedicineDetailsAsync(int lastId = 0, int rowCount = 1)
    {
        var result = await _pharmacyRepository.GetAllAsync();
        return _mapper.Map<MedicineResponseDto[]>(result);
    }

    public async Task<MedicineResponseDto> GetMedicineDetailsAsync(int medicineId)
    {
        var result = await _pharmacyRepository.GetByIdAsync(medicineId);
        return _mapper.Map<MedicineResponseDto>(result);
    }

    public Task<bool> RemoveMedicineDetailsAsync(int medicineId)
    {
        return _pharmacyRepository.DeleteAsync(medicineId);
    }

    public Task<bool> UpdateMedicineDetailsAsync(MedicineUpdateDto medicine)
    {
        var medicineEntity = _mapper.Map<Medicine>(medicine);
        return _pharmacyRepository.UpdateAsync(medicineEntity);
    }
}