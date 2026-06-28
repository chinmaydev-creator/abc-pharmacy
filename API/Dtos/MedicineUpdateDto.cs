namespace ABCPharmacyWebapi.Dtos;

public class MedicineUpdateDto
{
    public string FullName { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string? Notes { get; set; }
    public int Quantity { get; set; }
    public float Price { get; set; }
    public string? Brand { get; set; }
}