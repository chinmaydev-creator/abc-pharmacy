namespace ABCPharmacyWebapi.Models;

public class Medicine
{
    public int MedicineId { get; set; }
    public string FullName { get; set; }
    public string ExpiryDate { get; set; }
    public string? Notes { get; set; }
    public int Quantity { get; set; }
    public float Price { get; set; }
    public string? Brand { get; set; }
}