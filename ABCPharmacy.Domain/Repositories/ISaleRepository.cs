namespace ABCPharmacy.Domain.Repositories;

using ABCPharmacy.Domain.Entities;

public interface ISaleRepository
{
    Task<IReadOnlyList<Sale>> GetAllAsync();

    Task AddAsync(Sale sale);
}