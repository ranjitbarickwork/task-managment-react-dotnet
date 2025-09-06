using Microsoft.EntityFrameworkCore;
using TaskManagement.Data;
usQuerying TaskManagement.Models;

namespace TaskManagement.GraphQL
{
    public class 
    {
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Models.Task> GetAllTasks([Service] TaskContext context)
        {
            return context.Tasks.OrderByDescending(t => t.CreatedAt);
        }
        
        public async Task<Models.Task?> GetTaskById([Service] TaskContext context, int id)
        {
            return await context.Tasks.FindAsync(id);
        }
    }
}