using App.Core.Entities.ProductManagment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.ProductManagement
{
    public interface ICommentService
    {
        Task<IEnumerable<Comment>> GetAllCommentsAsync();
        Task<Comment?> GetCommentByIdAsync(int id);
        Task AddCommentAsync(Comment comment);
        Task UpdateCommentAsync(Comment comment);
        Task DeleteCommentAsync(int id);
    }
}
