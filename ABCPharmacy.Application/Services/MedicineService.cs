using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Exceptions;
using ABCPharmacy.Application.Interfaces;
using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Domain.Repositories;

namespace ABCPharmacy.Application.Services
{
    //Implement IMedicineService.
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _medicineRepository;

        public MedicineService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository;
        }

        public async Task<Guid> AddAsync(CreateMedicineDto medicineDto)
        {
            if (ValidateMedicineDto(medicineDto, out string validationMessage))
            {
                throw new BusinessException(validationMessage);
            }
            var normalizedFullName = medicineDto.FullName.Trim();
            var existingMedicine = await _medicineRepository.GetByNameAsync(normalizedFullName);
            if (existingMedicine is not null)
            {
                throw new BusinessException($"Medicine '{normalizedFullName}' already exists.");
            }

            var newMedicine = new Medicine
            {
                Id = Guid.NewGuid(),
                Name = normalizedFullName,
                Notes = medicineDto.Notes,
                ExpiryDate = medicineDto.ExpiryDate,
                Price = medicineDto.Price,
                Brand = medicineDto.Brand,
                Quantity = medicineDto.Quantity
            };
            await _medicineRepository.AddAsync(newMedicine);
            return newMedicine.Id;
        }

        private bool ValidateMedicineDto(CreateMedicineDto medicineDto, out string validationMessage)
        {
            if (medicineDto == null)
            {
                validationMessage = "Medicine data cannot be null.";
                return true;
            }
            if (string.IsNullOrWhiteSpace(medicineDto.FullName) || string.IsNullOrWhiteSpace(medicineDto.Brand))
            {
                validationMessage = "Medicine name and brand cannot be empty.";
                return true;
            }
            if (medicineDto.Price <= 0 || decimal.Round(medicineDto.Price, 2) != medicineDto.Price)
            {
                validationMessage = "Medicine price must be a positive value with two decimal places.";
                return true;
            }
            if (medicineDto.ExpiryDate <= DateTime.UtcNow)
            {
                validationMessage = "Expiry date must be in the future.";
                return true;
            }
            validationMessage = string.Empty;
            return false;
        }

        public async Task<IReadOnlyList<MedicineDto>> GetAllAsync()
        {
            var medicines = await _medicineRepository.GetAllAsync();
            return medicines.Select(m => new MedicineDto
            {
                Id = m.Id,
                FullName = m.Name,
                Brand = m.Brand,
                Price = m.Price,
                ExpiryDate = m.ExpiryDate,
                Quantity = m.Quantity,
            }).ToList();
        }

        public async Task<MedicineDto?> GetByIdAsync(Guid id)
        {
            var medicine = await _medicineRepository.GetByIdAsync(id);
            if (medicine == null)
            {
                return null;
            }

            return new MedicineDto
            {
                Id = medicine.Id,
                FullName = medicine.Name,
                Brand = medicine.Brand,
                Price = medicine.Price,
                Notes = medicine.Notes,
                ExpiryDate = medicine.ExpiryDate,
                Quantity = medicine.Quantity
            };
        }
    }
}