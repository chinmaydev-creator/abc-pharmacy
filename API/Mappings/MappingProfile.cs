using ABCPharmacyWebapi.Dtos;
using ABCPharmacyWebapi.Models;
using AutoMapper;

namespace ABCPharmacyWebapi.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Incoming maps
        CreateMap<MedicineCreateDto, Medicine>();
        CreateMap<MedicineUpdateDto, Medicine>();

        // Outgoing Maps
        CreateMap<Medicine, MedicineResponseDto>();
    }
}
