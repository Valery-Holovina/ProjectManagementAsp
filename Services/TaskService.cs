using Microsoft.EntityFrameworkCore;

public interface ITaskService
{
    Task<IEnumerable<TaskProj>> GetTaskAsync();
    Task<TaskProj?> GetTaskByIdAsync(int id);
    Task<TaskProj?> UpdateTaskAsync(int id, TaskProj taskProj);
    Task<TaskProj?> CreateTaskAsync(TaskProj taskProj);
    Task<TaskProj?> DeleteTaskAsync(int id);
}

public class TaskService: ITaskService
{
    private readonly ProjectContext _context;

    public TaskService(ProjectContext context)
    {
        _context = context;
    }


    public async Task<IEnumerable<TaskProj>> GetTaskAsync()
    {
        return await _context.TaskProjs.ToListAsync();
    }

    public async Task<TaskProj?> GetTaskByIdAsync(int id)
    {
        var taskProj =  await _context.TaskProjs.FindAsync(id);
        if(taskProj == null)
        {
            return null;
        }
        return taskProj;
    }


    public async  Task<TaskProj?> CreateTaskAsync(TaskProj taskProj)
    {
        await  _context.TaskProjs.AddAsync(taskProj);
        await _context.SaveChangesAsync();
        return taskProj;
    }


    public async  Task<TaskProj?> UpdateTaskAsync(int id, TaskProj taskProj)
    {
        var taskProjToUpdate = await _context.TaskProjs.FindAsync(id);
       if(taskProjToUpdate == null)
        {
            return null;
        }

        taskProjToUpdate.Title = taskProj.Title;
        taskProjToUpdate.Description = taskProj.Description;
        taskProjToUpdate.DueDate = taskProj.DueDate;
        taskProjToUpdate.IsCompleted = taskProj.IsCompleted;
        taskProjToUpdate.ProjectId = taskProj.ProjectId;
        taskProjToUpdate.AssignedUserId = taskProj.AssignedUserId;

        await _context.SaveChangesAsync();
        return taskProjToUpdate;
    }

    public async Task<TaskProj?> DeleteTaskAsync(int id)
    {
        var taskToDelete = await _context.TaskProjs.FindAsync(id);
        if (taskToDelete == null)
        {
             return null; 
        }
      
        _context.TaskProjs.Remove(taskToDelete);
        await _context.SaveChangesAsync();
        return taskToDelete;
    }
}

