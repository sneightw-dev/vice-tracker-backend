using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using ViceTracker.Models;

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserVice> UserVices => Set<UserVice>();
    public DbSet<RelapseRecord> Relapses => Set<RelapseRecord>();
}
