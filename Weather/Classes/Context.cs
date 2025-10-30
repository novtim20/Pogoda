using Microsoft.EntityFrameworkCore;
using System.Data.Entity;

namespace Weather.Classes
{
    public class Context : Microsoft.EntityFrameworkCore.DbContext
    {
        public Microsoft.EntityFrameworkCore.DbSet<DataWeather> DataWeather { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseMySql("server=localhost;database=pr8_0202;user=root;pwd=Asdfg123;", new MySqlServerVersion(new System.Version(8,0,11)));
    }
}
