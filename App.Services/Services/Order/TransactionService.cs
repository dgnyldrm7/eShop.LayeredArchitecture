using TransactionEntity = App.Core.Entities.OrderManagment.Transaction;
using App.Core.Interfaces;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;
using App.Core.Interfaces.Services.OrderManagement;

namespace App.Services.Services.Order
{
    public class TransactionService : ITransactionService
    {
        private readonly ILogger<TransactionService> _logger;
        private readonly IGenericRepository<TransactionEntity> _transactionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TransactionService(
            IGenericRepository<TransactionEntity> transactionRepository,
            ILogger<TransactionService> logger,
            IUnitOfWork unitOfWork)
        {
            _transactionRepository = transactionRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TransactionEntity>> GetAllTransactionsAsync()
        {
            return await _transactionRepository.GetAllAsync();
        }

        public async Task<TransactionEntity?> GetTransactionByIdAsync(int id)
        {
            return await _transactionRepository.GetByIdAsync(id);
        }

        public async Task AddTransactionAsync(TransactionEntity transaction)
        {
            _transactionRepository.Add(transaction);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateTransactionAsync(TransactionEntity transaction)
        {
            _transactionRepository.Update(transaction);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteTransactionAsync(int id)
        {
            _transactionRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
