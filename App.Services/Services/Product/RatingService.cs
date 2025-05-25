using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.Product
{
    public class RatingService : IRatingService
    {
        private readonly ILogger<RatingService> _logger;
        private readonly IGenericRepository<Rating> _ratingRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RatingService(
            IGenericRepository<Rating> ratingRepository,
            ILogger<RatingService> logger,
            IUnitOfWork unitOfWork)
        {
            _ratingRepository = ratingRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Rating>> GetAllRatingsAsync()
        {
            return await _ratingRepository.GetAllAsync();
        }

        public async Task<Rating?> GetRatingByIdAsync(int id)
        {
            return await _ratingRepository.GetByIdAsync(id);
        }

        public async Task AddRatingAsync(Rating rating)
        {
            _ratingRepository.Add(rating);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateRatingAsync(Rating rating)
        {
            _ratingRepository.Update(rating);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteRatingAsync(int id)
        {
            _ratingRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
