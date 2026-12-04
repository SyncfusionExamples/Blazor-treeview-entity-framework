using Microsoft.EntityFrameworkCore;
using SQLTreeView.Data;

namespace SQLTreeView.Shared.DataAccess
{
    public class OrganizationContext : DbContext
    {
        public virtual DbSet<OrganizationDetails> Organization { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Set the "TreeViewConnectionString" environment variable to use a different SQL Server
                // (for example SQL Server in Docker) instead of the LocalDB default below.
                var connectionString = Environment.GetEnvironmentVariable("TreeViewConnectionString");
                optionsBuilder.UseSqlServer(string.IsNullOrEmpty(connectionString) ? GetLocalDbConnectionString() : connectionString);
            }
        }

        // Attaches the NORTHWND.MDF file shipped in SQLTreeView.Shared/App_Data to LocalDB.
        private static string GetLocalDbConnectionString()
        {
            var mdfPath = Path.Combine("SQLTreeView.Shared", "App_Data", "NORTHWND.MDF");
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                var candidate = Path.Combine(dir.FullName, mdfPath);
                if (File.Exists(candidate))
                {
                    mdfPath = candidate;
                    break;
                }
            }
            return $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename='{mdfPath}';Integrated Security=True;Connect Timeout=30";
        }
    }
}
