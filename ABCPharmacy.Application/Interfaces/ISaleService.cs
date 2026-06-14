using ABCPharmacy.Application.DTOs;

namespace ABCPharmacy.Application.Interfaces;

public interface ISaleService
{
    Task<Guid> RecordSaleAsync(CreateSaleDto saleDto);

    Task<IReadOnlyList<SaleDto>> GetAllAsync();
}