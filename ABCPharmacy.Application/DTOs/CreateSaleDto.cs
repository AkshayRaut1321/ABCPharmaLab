namespace ABCPharmacy.Application.DTOs;

public class CreateSaleDto
{
    public Guid MedicineId { get; set; }

    public int QuantitySold { get; set; }
}