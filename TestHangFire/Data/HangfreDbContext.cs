using Microsoft.EntityFrameworkCore;

namespace TestHangFire.Data
{
    public class HangfreDbContext : DbContext
    {
        public HangfreDbContext(DbContextOptions options) : base(options)
        {
        }

        protected HangfreDbContext()
        {
        }
    }
}
