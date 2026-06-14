namespace ABCPharmacy.Application.DTOs;

public class SaleDto
{
    public Guid Id { get; set; }

    public Guid MedicineId { get; set; }

    public int QuantitySold { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime SaleDate { get; set; }
}