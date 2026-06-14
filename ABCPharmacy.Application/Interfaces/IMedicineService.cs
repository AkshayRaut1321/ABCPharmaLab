using ABCPharmacy.Application.DTOs;

namespace ABCPharmacy.Application.Interfaces;

public interface IMedicineService
{
    Task<IReadOnlyList<MedicineDto>> GetAllAsync();

    Task<MedicineDto?> GetByIdAsync(Guid id);

    Task<Guid> AddAsync(CreateMedicineDto medicineDto);
}