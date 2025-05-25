using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.Product
{
    public class AnswerService : IAnswerService
    {
        private readonly ILogger<AnswerService> _logger;
        private readonly IGenericRepository<Answer> _answerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AnswerService(
            IGenericRepository<Answer> answerRepository,
            ILogger<AnswerService> logger,
            IUnitOfWork unitOfWork)
        {
            _answerRepository = answerRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Answer>> GetAllAnswersAsync()
        {
            return await _answerRepository.GetAllAsync();
        }

        public async Task<Answer?> GetAnswerByIdAsync(int id)
        {
            return await _answerRepository.GetByIdAsync(id);
        }

        public async Task AddAnswerAsync(Answer answer)
        {
            _answerRepository.Add(answer);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateAnswerAsync(Answer answer)
        {
            _answerRepository.Update(answer);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteAnswerAsync(int id)
        {
            _answerRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
