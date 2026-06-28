
using System.ComponentModel.DataAnnotations;

namespace ABCPharmacyWebapi.Dtos;

public class MedicineCreateDto
{
    [Required]
    public string FullName { get; set; }
    [Required]
    public string ExpiryDate { get; set; }
    public string? Notes { get; set; }
    public int Quantity { get; set; }
    public float Price { get; set; }
    public string? Brand { get; set; }
}