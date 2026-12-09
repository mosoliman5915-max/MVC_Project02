using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModel.Trainers;

namespace MVC_Project02.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRipository _trainerRepository;

        public TrainerService(ITrainerRipository trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                DateOfBirth = t.DateOfBirth,
                Gender = t.Gender,
                Specialities = t.Specialities,
                HireDate = t.HireDate,
                Address = $"{t.Address.BuildingNumber} {t.Address.Street}, {t.Address.City}"
            });
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: false, ct: ct);
            if (trainer is null) return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth,
                Gender = trainer.Gender,
                Specialities = trainer.Specialities,
                HireDate = trainer.HireDate,
                Address = $"{trainer.Address.BuildingNumber} {trainer.Address.Street}, {trainer.Address.City}"
            };
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerForUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: false, ct: ct);
            if (trainer is null) return null;

            return new UpdateTrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth,
                Gender = trainer.Gender,
                Specialities = trainer.Specialities,
                HireDate = trainer.HireDate,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            bool exists = await _trainerRepository.AnyAsync(
                t => t.Email == model.Email || t.Phone == model.Phone, ct);

            if (exists) return false;

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialities = model.Specialities,
                HireDate = model.HireDate,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<bool> UpdateTrainerAsync(UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            bool duplicate = await _trainerRepository.AnyAsync(
                t => (t.Email == model.Email || t.Phone == model.Phone) && t.Id != model.Id, ct);

            if (duplicate) return false;

            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == model.Id, tracking: true, ct: ct);
            if (trainer is null) return false;

            trainer.Name = model.Name;
            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.DateOfBirth = model.DateOfBirth;
            trainer.Gender = model.Gender;
            trainer.Specialities = model.Specialities;
            trainer.HireDate = model.HireDate;

            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}