using Microsoft.EntityFrameworkCore;


public class ProjectContext : DbContext
{
    public ProjectContext(DbContextOptions<ProjectContext> options) : base(options)
    {
        
    }
    public DbSet<User> Users => Set<User>();
    public DbSet<TaskProj> TaskProjs => Set<TaskProj>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // USERS
    modelBuilder.Entity<User>().HasData(
        new User { Id = 1, Name = "Valery" },
        new User { Id = 2, Name = "Aaron" }
    );

    // PROJECTS
    modelBuilder.Entity<Project>().HasData(
        new Project
        {
            Id = 1,
            Name = "Website",
            Description = "Build company website",
            OwnerId = 1,
            CreatedAt = DateTime.UtcNow
        },
        new Project
        {
            Id = 2,
            Name = "Mobile App",
            Description = "Build mobile app",
            OwnerId = 2,
            CreatedAt = DateTime.UtcNow
        }
    );

    // TASKS
    modelBuilder.Entity<TaskProj>().HasData(
        new TaskProj
        {
            Id = 1,
            Title = "Create Login Page",
            Description = "Design and implement login",
            ProjectId = 1,
            AssignedUserId = 2,
            IsCompleted = false
        },
        new TaskProj
        {
            Id = 2,
            Title = "Setup Database",
            Description = "Configure EF Core DB",
            ProjectId = 1,
            AssignedUserId = 1,
            IsCompleted = false
        }
    );
}
}