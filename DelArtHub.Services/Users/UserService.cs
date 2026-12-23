using DelArtHub.Core.Data;
using DelArtHub.Core.Enums;
using DelArtHub.Core.Models;
using DelArtHub.Services.Users.Dtos;
using DelArtHub.Services.Users.Filters;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Users;

public sealed class UserService(DelArtHubDbContext dbContext) : IUserService
{
    public async Task<IReadOnlyList<DropdownOption>> GetChoreographersAsync(
        int[]? danceStyleIds = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = dbContext.Users
                .AsNoTracking()
                .Where(user => user.Role != null && user.Role.Code == UserRoleEnum.Choreographer.ToString());

            if (danceStyleIds != null && danceStyleIds.Any())
            {
                query = query
                    .Where(user => user.ChoreographerDanceStyles
                        .Where(x => x.DanceStyleId.HasValue)
                        .Any(x => danceStyleIds.Contains(x.DanceStyleId!.Value)));
            }
            return await query
                .Select(user => new DropdownOption
                {
                    Value = user.Id,
                    Text = $"{user.FirstName ?? string.Empty} {user.LastName ?? string.Empty}"
                })
                .ToListAsync(cancellationToken);
        }
        catch (TaskCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Запрос отменён клиентом — это ожидаемая ситуация.
            // Не логируем как ошибку.
            throw;
        }
        catch (Exception)
        {
            // Логируем ошибку и пробрасываем исключение дальше.
            throw;
        }
    }

    public async Task<PagedResult<UserDto>> GetUsersAsync(
        UserFilter filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var page = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var skip = (int)Math.Min((long)(page - 1) * pageSize, int.MaxValue);

        var query = dbContext.Users.AsNoTracking();

        if (filter.RoleId.HasValue)
        {
            query = query.Where(user => user.RoleId == filter.RoleId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(user =>
                user.TelegramId.Contains(search) ||
                (user.UserName != null && user.UserName.Contains(search)) ||
                (user.FirstName != null && user.FirstName.Contains(search)) ||
                (user.LastName != null && user.LastName.Contains(search)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(user => user.Id)
            .Skip(skip)
            .Take(pageSize)
            .Select(user => new UserDto(
                user.Id,
                user.TelegramId,
                user.UserName,
                user.FirstName,
                user.LastName,
                user.RoleId,
                user.Instagram,
                user.Telegram,
                user.CreatedAt,
                user.SendMess,
                user.TelegramChatId))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserDto>(items, page, pageSize, totalCount);
    }
}
