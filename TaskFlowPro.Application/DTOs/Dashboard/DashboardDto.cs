namespace TaskFlowPro.Application.DTOs.Dashboard
{
    public class DashboardDto
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int ProductivityScore { get; set; }
        public double CompletionPercentage { get; set; }
    }
}
