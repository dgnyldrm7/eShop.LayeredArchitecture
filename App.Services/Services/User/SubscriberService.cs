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
            if (subscriber == null || string.IsNullOrWhiteSpace(subscriber.Email))
                return ServiceResult.FailResult("Geçerli bir e-posta adresi giriniz.");

            var queryable = await _subscriberRepository.GetQueryable();

            bool exists = queryable.Any(s => s.Email == subscriber.Email);

            if (exists)
                return ServiceResult.FailResult("Bu e-posta zaten kayıtlı.");

            var entity = new Subscriber
            {
                Email = subscriber.Email.Trim(),
                SubscribedOn = DateTime.UtcNow,
                IsActive = true
            };

            _subscriberRepository.Add(entity);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Abonelik başarıyla oluşturuldu.", entity);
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
