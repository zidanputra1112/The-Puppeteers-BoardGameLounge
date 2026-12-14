using Microsoft.EntityFrameworkCore;

namespace BoardGameLoungeHub.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<BoardGame> BoardGames { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<RentalTransaction> RentalTransactions { get; set; }
        public DbSet<DungeonMaster> DungeonMasters { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }
        public DbSet<SessionBooking> SessionBookings { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
    }
}