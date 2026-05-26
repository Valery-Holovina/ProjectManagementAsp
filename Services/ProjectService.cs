using Microsoft.EntityFrameworkCore;

public interface IProjectService
{
    public Task<IEnumerable<Project>> GetProjectsAsync();
    public Task<Project?> GetProjectByIdAsync(int id);
    public Task<Project?> CreateProjectAsync(Project project);
    public Task<Project?> UpdateProjectAsync(int id, Project project);
    public Task<Project?> DeleteProjectAsync(int id);
}

public class ProjectService : IProjectService
{
    private readonly ProjectContext _context;

    public ProjectService(ProjectContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetProjectsAsync()
    {
        return await _context.Projects.ToListAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _context.Projects.FindAsync(id);

    }

    public async Task<Project?> CreateProjectAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<Project?> UpdateProjectAsync(int id, Project project)
    {
        var projToUpdate = await _context.Projects.FindAsync(id);

        if(projToUpdate == null)
        {
            return null;
        }

        projToUpdate.Name = project.Name;
        projToUpdate.Description = project.Description;
        projToUpdate.OwnerId = project.OwnerId;
        projToUpdate.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return projToUpdate;
    }

    public async Task<Project?> DeleteProjectAsync(int id)
    {
        var projToDelete = await _context.Projects.FindAsync(id);
        if(projToDelete == null)
        {
            return null;
        }
        _context.Projects.Remove(projToDelete);
        await _context.SaveChangesAsync();
        return projToDelete;
    }

}