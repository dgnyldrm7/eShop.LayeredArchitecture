using App.Core.DTOs.User;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Result;

namespace App.Services.Services.User
{
    public class SubscriberService : ISubscriberService
    {

        private readonly IGenericRepository<Subscriber> _subscriberRepository;
        private readonly IUnitOfWork unitOfWork;

        public SubscriberService(IGenericRepository<Subscriber> subscriberRepository, IUnitOfWork unitOfWork)
        {
            _subscriberRepository = subscriberRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> AddSubscribeAsync(SubscriberDto subscriber)
        {
            if (subscriber == null || string.IsNullOrWhiteSpace(subscriber.FullName))
                return ServiceResult.FailResult("Geçerli bir isim soy isim giriniz.");

            if (subscriber == null || string.IsNullOrWhiteSpace(subscriber.Number))
                return ServiceResult.FailResult("Geçerli bir numara giriniz.");

            if (subscriber.Number.StartsWith('0'))
                return ServiceResult.FailResult("Başta sıfır olmadan giriniz.");

            var queryable = await _subscriberRepository.GetQueryable();

            var filteredSubscribersNumberTypes = subscriber.Number.Trim().Replace(" ", "").TrimStart('0');

            bool exists = queryable.Any(s => s.Number == filteredSubscribersNumberTypes);

            if (exists)
                return ServiceResult.FailResult("Bu numara zaten kayıtlıdır.");

            var entity = new Subscriber
            {
                FullName = subscriber.FullName,
                Number = filteredSubscribersNumberTypes,
                SubscribedOn = DateTime.UtcNow,
                IsActive = true
            };

            _subscriberRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Abonelik başarıyla oluşturuldu.", entity);
        }

        public async Task<ServiceResult> GetAllSubscribersAsync()
        {
            var subscibers = await _subscriberRepository.GetAllAsync();

            if(!subscibers.Any())
            {
                return ServiceResult.FailResult("Abone bulunamadı.");
            }

            return ServiceResult.SuccessResult("Aboneler listelendi.", subscibers);
        }

        public async Task<ServiceResult> RemoveSubscriberAsync(int subscriberId)
        {
            if (subscriberId < 1)
                return ServiceResult.FailResult("Geçersiz abone kimliği.");

            var subscriber = await _subscriberRepository.GetByIdAsync(subscriberId);
            if (subscriber == null)
                return ServiceResult.FailResult("Abone bulunamadı.");

            _subscriberRepository.Delete(subscriber.Id);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Abonelik başarıyla kaldırıldı.", subscriberId);
        }

    }
}
