using TaskManagement.Data;
using TaskManagement.Models;
using TaskStatus = TaskManagement.Models.TaskStatus;

namespace TaskManagement.GraphQL
{
    public class Mutation
    {
        public async Task<Models.Task> CreateTask([Service] TaskContext context, CreateTaskInput input)
        {
            var task = new Models.Task
            {
                Title = input.Title,
                Description = input.Description ?? string.Empty,
                Status = TaskStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            
            context.Tasks.Add(task);
            await context.SaveChangesAsync();
            
            return task;
        }
        
        public async Task<Models.Task> UpdateTaskStatus([Service] TaskContext context, UpdateTaskStatusInput input)
        {
            var task = await context.Tasks.FindAsync(input.Id);
            if (task == null)
            {
                throw new ArgumentException($"Task with ID {input.Id} not found.");
            }
            
            task.Status = input.Status;
            task.UpdatedAt = DateTime.UtcNow;
            
            await context.SaveChangesAsync();
            
            return task;
        }
        
        public async Task<bool> DeleteTask([Service] TaskContext context, int id)
        {
            var task = await context.Tasks.FindAsync(id);
            if (task == null)
            {
                return false;
            }
            
            context.Tasks.Remove(task);
            await context.SaveChangesAsync();
            
            return true;
        }
    }
    
    public record CreateTaskInput(string Title, string? Description);
    public record UpdateTaskStatusInput(int Id, Models.TaskStatus Status);
}