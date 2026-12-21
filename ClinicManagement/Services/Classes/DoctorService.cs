using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            // The Clinic is loaded because DoctorDto needs ClinicName.
            var doctors = await _doctorRepository.GetAllWithIncludesAsync(ct, d => d.Clinic);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithIncludesAsync(id, ct, d => d.Clinic);

            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);

            // Read it back with its Clinic so the response carries ClinicName.
            var created = await _doctorRepository.GetByIdWithIncludesAsync(doctor.Id, ct, d => d.Clinic);

            return _mapper.Map<DoctorDto>(created ?? doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

            if (doctor is null) return false;

            _mapper.Map(dto, doctor);

            var result = await _doctorRepository.UpdateAsync(doctor, ct) > 0;

            return result;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

            if (doctor is null) return false;

            var result = await _doctorRepository.DeleteAsync(doctor, ct) > 0;

            return result;
        }
    }
}
