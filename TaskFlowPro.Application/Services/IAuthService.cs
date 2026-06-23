using System.Threading.Tasks;
using TaskFlowPro.Application.DTOs.Auth;

namespace TaskFlowPro.Application.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
