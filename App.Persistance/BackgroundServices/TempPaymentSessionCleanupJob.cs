using App.Persistance.DbContext;
using Microsoft.EntityFrameworkCore;

namespace App.Persistance.BackgroundServices
{
    public class TempPaymentSessionCleanupJob
    {
        private readonly AppDbContext _context;

        public TempPaymentSessionCleanupJob(AppDbContext context)
        {
            _context = context;
        }

        public async Task CleanAsync()
        {
            var threshold = DateTime.UtcNow.AddDays(-1); // 1 günden eski

            var sessions = await _context.TempPaymentSessions
                .Where(x => x.CreatedDate < threshold)
                .ToListAsync();

            _context.TempPaymentSessions.RemoveRange(sessions);
            await _context.SaveChangesAsync();
        }
    }
}
