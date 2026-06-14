namespace ABCPharmacy.Domain.Entities
{
    //This sale is like sale order of multiple medicines. It will have a list of medicines and their quantities and prices.
    public class  Sale
    {
        public Guid Id { get; set; }

        public Guid MedicineId { get; set; }

        public int QuantitySold { get; set; }

        public decimal UnitPrice { get; set; }

        public DateTime SaleDate { get; set; }
    }
}