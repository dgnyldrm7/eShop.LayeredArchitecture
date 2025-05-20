using PaymentEntity = App.Core.Entities.OrderManagment.Payment;
using App.Core.Interfaces;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;
using App.Core.Interfaces.Services.OrderManagement;

namespace App.Services.Services.Order
{
    public class PaymentService : IPaymentService
    {
        private readonly ILogger<PaymentService> _logger;
        private readonly IGenericRepository<PaymentEntity> _paymentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(
            IGenericRepository<PaymentEntity> paymentRepository,
            ILogger<PaymentService> logger,
            IUnitOfWork unitOfWork)
        {
            _paymentRepository = paymentRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PaymentEntity>> GetAllPaymentsAsync()
        {
            return await _paymentRepository.GetAllAsync();
        }

        public async Task<PaymentEntity?> GetPaymentByIdAsync(int id)
        {
            return await _paymentRepository.GetByIdAsync(id);
        }

        public async Task AddPaymentAsync(PaymentEntity payment)
        {
            _paymentRepository.Add(payment);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdatePaymentAsync(PaymentEntity payment)
        {
            _paymentRepository.Update(payment);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeletePaymentAsync(int id)
        {
            _paymentRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
