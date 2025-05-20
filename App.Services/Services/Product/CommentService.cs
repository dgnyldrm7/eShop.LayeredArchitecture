using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.Product
{
    public class CommentService : ICommentService
    {
        private readonly ILogger<CommentService> _logger;
        private readonly IGenericRepository<Comment> _commentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CommentService(
            IGenericRepository<Comment> commentRepository,
            ILogger<CommentService> logger,
            IUnitOfWork unitOfWork)
        {
            _commentRepository = commentRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Comment>> GetAllCommentsAsync()
        {
            return await _commentRepository.GetAllAsync();
        }

        public async Task<Comment?> GetCommentByIdAsync(int id)
        {
            return await _commentRepository.GetByIdAsync(id);
        }

        public async Task AddCommentAsync(Comment comment)
        {
            _commentRepository.Add(comment);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateCommentAsync(Comment comment)
        {
            _commentRepository.Update(comment);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteCommentAsync(int id)
        {
            _commentRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
