using WebApp.Dtos;

namespace WebApp.Services;

public interface IMonthlyStatsService
{
    Task<IReadOnlyList<MonthlyStatDto>> GetForUserAsync(int userId, CancellationToken ct);
}
