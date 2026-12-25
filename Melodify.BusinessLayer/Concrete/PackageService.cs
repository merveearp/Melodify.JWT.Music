using Mapster;
using Melodify.BusinessLayer.Abstract;
using Melodify.DataAccessLayer.Abstract;
using Melodify.DataAccessLayer.Concrete;
using Melodify.DataAccessLayer.Context;
using Melodify.DtoLayer.PackagesDtos;
using Melodify.EntityLayer.Entities;
using Melodify.EntityLayer.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Melodify.BusinessLayer.Concrete
{
    public class PackageService : IPackageService
    {
        private readonly IGenericRepository<Package> _genericRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;


        public PackageService(IGenericRepository<Package> genericRepository, IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _genericRepository = genericRepository;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task ChangePackageAsync(string userId, int packageId)
        {
            var user = await _userManager.Users
                .Include(x=>x.UserUsage)
                .FirstOrDefaultAsync(x=>x.Id==userId);

            if(user is null)
            {
                throw new KeyNotFoundException("Kullanıcı Bulunamadı!");
            }
            var usage = user.UserUsage;

            if (usage is null)
            {
                throw new KeyNotFoundException("Kullanım kaydı bulunamadı!");
            }

            var selectedPackage = await _genericRepository.GetByIdAsync(packageId);

            if (selectedPackage is null)
            {
                throw new KeyNotFoundException("Seçilen paket bulunamadı!");
            }

            if (!selectedPackage.IsActive)
            {
                throw new InvalidOperationException("Bu paket şu anda kullanılamıyor!");
            }

            if (user.PackageId == packageId)
            {
                throw new InvalidOperationException("Zaten bu paketi kullanıyorsunuz!");
            }

            user.PackageId = selectedPackage.PackageId;

            var now = DateTime.UtcNow;

            usage.MonthlyListeningCount = 0;
            usage.HourlySkipCount = 0;
            usage.ListeningsSinceLastAd = 0;

            usage.ListeningMonthStartUtc = now;
            usage.SkipHourStartUtc = now;
            user.PackageStartDate = now;
            user.PackageEndDate = selectedPackage.Level == PackageLevel.Free
                ? null
                : now.AddMonths(1);


            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Paket güncellenemedi!");
            }
        }

        public async Task<List<ResultPackageDto>> GetAllAsync()
        {
            var valeus = await _genericRepository.GetAllAsync();
            return valeus.Adapt<List<ResultPackageDto>>();
        }

        public async Task<ResultPackageDto> GetByIdAsync(int id)
        {
            var value = await _genericRepository.GetByIdAsync(id);
            if(value is null)
            {
                throw new KeyNotFoundException("Seçtiğiniz paket bulunamadı");
            }
            return value.Adapt<ResultPackageDto>();
        }

        public async Task UpdateAsync(UpdatePackageDto updateDto)
        {
            var value = await _genericRepository.GetByIdAsync(updateDto.PackageId);
            if (value is null)
            {
                throw new KeyNotFoundException("Seçtiğiniz paket bulunamadı");
            }

            updateDto.Adapt(value);
            _genericRepository.Update(value);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
