using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskFlowPro.Application.DTOs.Tasks;
using TaskFlowPro.Domain.Entities;
using TaskFlowPro.Infrastructure.Data;

namespace TaskFlowPro.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _context.Tasks.ToListAsync();
            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                AssigneeId = t.AssigneeId,
                CategoryId = t.CategoryId
            });
        }

        public async Task<TaskDto> GetTaskByIdAsync(int id)
        {
            var t = await _context.Tasks.FindAsync(id);
            if (t == null) throw new Exception("Task not found");

            return new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                AssigneeId = t.AssigneeId,
                CategoryId = t.CategoryId
            };
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                AssigneeId = dto.AssigneeId,
                CategoryId = dto.CategoryId > 0 ? dto.CategoryId : 1
            };

            foreach (var tagId in dto.TagIds)
            {
                task.TaskTags.Add(new TaskTag { TagId = tagId });
            }

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return await GetTaskByIdAsync(task.Id);
        }

        public async Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var task = await _context.Tasks.Include(t => t.TaskTags).FirstOrDefaultAsync(t => t.Id == id);
            if (task == null) throw new Exception("Task not found");

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.Priority = dto.Priority;
            task.DueDate = dto.DueDate;
            task.AssigneeId = dto.AssigneeId;
            task.CategoryId = dto.CategoryId > 0 ? dto.CategoryId : task.CategoryId;
            task.UpdatedAt = DateTime.UtcNow;

            task.TaskTags.Clear();
            foreach (var tagId in dto.TagIds)
            {
                task.TaskTags.Add(new TaskTag { TagId = tagId });
            }

            await _context.SaveChangesAsync();

            return await GetTaskByIdAsync(task.Id);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
