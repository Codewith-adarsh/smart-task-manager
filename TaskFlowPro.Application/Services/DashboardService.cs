using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TaskFlowPro.Application.DTOs.Dashboard;
using TaskFlowPro.Infrastructure.Data;

namespace TaskFlowPro.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardStatsAsync()
        {
            var totalTasks = await _context.Tasks.CountAsync();
            var completedTasks = await _context.Tasks.CountAsync(t => t.Status == "Completed");
            var pendingTasks = await _context.Tasks.CountAsync(t => t.Status == "Pending");
            var overdueTasks = await _context.Tasks.CountAsync(t => t.DueDate.HasValue && t.DueDate.Value < DateTime.UtcNow && t.Status != "Completed");

            double completionPercentage = totalTasks > 0 ? (completedTasks / (double)totalTasks) * 100 : 0;
            int productivityScore = (int)(completionPercentage * 0.8) + (totalTasks > 0 ? 20 : 0); // Mock formula

            return new DashboardDto
            {
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                PendingTasks = pendingTasks,
                OverdueTasks = overdueTasks,
                CompletionPercentage = Math.Round(completionPercentage, 2),
                ProductivityScore = productivityScore
            };
        }
    }
}
