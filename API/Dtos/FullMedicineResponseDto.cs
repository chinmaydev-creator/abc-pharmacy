
using System.ComponentModel.DataAnnotations;

namespace ABCPharmacyWebapi.Dtos;

public class FullMedicineResponseDto
{
    public int MedicineId { get; set; }
    public string FullName { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int Quantity { get; set; }
    public float Price { get; set; }
    public string? Brand { get; set; }
    public string? Notes { get; set; }
}