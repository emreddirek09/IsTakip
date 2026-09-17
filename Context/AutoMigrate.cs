using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore; 

namespace IsTakip.Context
{
    public class AutoMigrate : IAutoMigrate
    {
        public async Task DbMigrationAsync(bool aktif)
        {
            if (aktif)
            {
                using (var context = new Context.IsTakipDbContext())
                {

                    await context.Database.MigrateAsync();
                }
            }
         
        }
        
    }
}
