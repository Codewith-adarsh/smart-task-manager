using System.Threading.Tasks;
using TaskFlowPro.Application.DTOs.Dashboard;

namespace TaskFlowPro.Application.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardStatsAsync();
    }
}
