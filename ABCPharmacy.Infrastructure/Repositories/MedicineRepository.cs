using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Domain.Repositories;
using ABCPharmacy.Infrastructure.Persistence;

namespace ABCPharmacy.Infrastructure.Repositories;

public class MedicineRepository : IMedicineRepository
{
    private readonly JsonFileStorage _storage;

    public MedicineRepository(JsonFileStorage storage)
    {
        _storage = storage;
    }

    public async Task<IReadOnlyList<Medicine>> GetAllAsync()
    {
        return await _storage.ReadAsync<Medicine>(Constants.MedicinesStoragePath);
    }

    public async Task<Medicine?> GetByIdAsync(Guid id)
    {
        var medicines = await _storage.ReadAsync<Medicine>(Constants.MedicinesStoragePath);

        return medicines.FirstOrDefault(x => x.Id == id);
    }

    public async Task AddAsync(Medicine medicine)
    {
        var medicines = await _storage.ReadAsync<Medicine>(Constants.MedicinesStoragePath);

        medicines.Add(medicine);

        await _storage.WriteAsync(Constants.MedicinesStoragePath, medicines);
    }

    public async Task UpdateAsync(Medicine medicine)
    {
        var medicines = await _storage.ReadAsync<Medicine>(Constants.MedicinesStoragePath);

        var existing = medicines.First(x => x.Id == medicine.Id);

        existing.Name = medicine.Name;
        existing.Notes = medicine.Notes;
        existing.Brand = medicine.Brand;
        existing.Price = medicine.Price;
        existing.Quantity = medicine.Quantity;
        existing.ExpiryDate = medicine.ExpiryDate;

        await _storage.WriteAsync(Constants.MedicinesStoragePath, medicines);
    }

    public async Task<Medicine?> GetByNameAsync(string fullName)
    {
        var medicines = await _storage.ReadAsync<Medicine>(Constants.MedicinesStoragePath);

        return medicines.FirstOrDefault(x => x.Name.Equals(fullName, StringComparison.OrdinalIgnoreCase));
    }
}