namespace CommandRunner.Data;

using CommandRunner.Models;
using Microsoft.EntityFrameworkCore;


public class CommandRunnerDbContext : DbContext
{
    DbSet<Config> Configs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=~/dotnetPlayground/CommandRunner/CommandRunner.db");
    }
}
