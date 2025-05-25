using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.Product
{
    public class QuestionService : IQuestionService
    {
        private readonly ILogger<QuestionService> _logger;
        private readonly IGenericRepository<Question> _questionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public QuestionService(
            IGenericRepository<Question> questionRepository,
            ILogger<QuestionService> logger,
            IUnitOfWork unitOfWork)
        {
            _questionRepository = questionRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Question>> GetAllQuestionsAsync()
        {
            return await _questionRepository.GetAllAsync();
        }

        public async Task<Question?> GetQuestionByIdAsync(int id)
        {
            return await _questionRepository.GetByIdAsync(id);
        }

        public async Task AddQuestionAsync(Question question)
        {
            _questionRepository.Add(question);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateQuestionAsync(Question question)
        {
            _questionRepository.Update(question);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteQuestionAsync(int id)
        {
            _questionRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
