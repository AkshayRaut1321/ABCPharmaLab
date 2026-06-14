using ABCPharmacy.Domain.Entities;

namespace ABCPharmacy.Domain.Repositories
{
    //This application should provide features like view list and add medicine details. Page should have search capability which can query on name of medicine attribute. [Good to have]
    public interface IMedicineRepository
    {
        Task<IReadOnlyList<Medicine>> GetAllAsync();

        Task<Medicine?> GetByIdAsync(Guid id);

        Task<Medicine?> GetByNameAsync(string fullName);

        Task AddAsync(Medicine medicine);

        Task UpdateAsync(Medicine medicine);
    }
}