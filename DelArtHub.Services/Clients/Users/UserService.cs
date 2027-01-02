using DelArtHub.Data;
using DelArtHub.Common.Enums;
using DelArtHub.Common.Models;
using DelArtHub.Services.Clients.Users.Dtos;
using DelArtHub.Services.Clients.Users.Filters;
using Microsoft.EntityFrameworkCore;

namespace DelArtHub.Services.Clients.Users;

public sealed class UserService(DelArtHubDbContext dbContext) : IUserService
{
    public async Task<UserDetailsDto?> GetUserDetailsAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.Users
                .AsNoTracking()
                .Where(user => user.Id == id)
                .Select(user => new UserDetailsDto(
                    user.Id,
                    $"{user.FirstName ?? string.Empty} {user.LastName ?? string.Empty}".Trim(),
                    user.FullInfo,
                    user.Achievements,
                    user.ChoreographerDanceStyles
                        .Where(choreographerDanceStyle => choreographerDanceStyle.DanceStyle != null)
                        .Select(choreographerDanceStyle => new UserDanceStyleDto(
                            choreographerDanceStyle.DanceStyle!.Id,
                            choreographerDanceStyle.DanceStyle.Name))
                        .ToArray(),
                    user.ChoreographedGroups
                        .Where(group => group.GroupType != null && group.GroupType.Code == "regular_group")
                        .Select(group => new UserGroupDto(
                            group.Id,
                            group.Trains,
                            group.DanceStyleId,
                            group.DanceStyle.Name))
                        .ToArray()))
                .SingleOrDefaultAsync(cancellationToken);
        }
        catch (TaskCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            throw;
        }
    }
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

        var query = dbContext.Users
            .AsNoTracking()
            .Where(user => user.Role != null && user.Role.Code == UserRoleEnum.Choreographer.ToString());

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
                $"{user.FirstName} {user.LastName}",
                user.Instagram,
                user.Telegram,
                user.ShortInfo))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserDto>(items, page, pageSize, totalCount);
    }
}

