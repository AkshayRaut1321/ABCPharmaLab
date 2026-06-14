using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Domain.Repositories;
using ABCPharmacy.Infrastructure.Persistence;

namespace ABCPharmacy.Infrastructure.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly JsonFileStorage _storage;

    public SaleRepository(JsonFileStorage storage)
    {
        _storage = storage;
    }

    public async Task<IReadOnlyList<Sale>> GetAllAsync()
    {
        return await _storage.ReadAsync<Sale>(Constants.SalesStoragePath);
    }

    public async Task AddAsync(Sale sale)
    {
        var sales = await _storage.ReadAsync<Sale>(Constants.SalesStoragePath);

        sales.Add(sale);

        await _storage.WriteAsync(Constants.SalesStoragePath, sales);
    }
}