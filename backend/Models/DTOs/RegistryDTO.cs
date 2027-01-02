using System.Text.Json;

namespace backend.Models.DTOs;

public record SessionDTO(Guid Id, string? DisplayName);
public record ProfileDTO(Guid Id, string DisplayName, string? Email, DateTimeOffset CreatedAt, string[] OauthProviders);
public record ProfileUpdateDTO(string DisplayName);
public record PageDTO<T>(T[] Items, int Page, int PageSize, int Total);
public record ServiceCreateDTO(string Name, string? Description, string? Category);
public record ServiceUpdateDTO(string? Description, string? Category);
public record ServiceDTO(Guid Id, string Name, string? Description, string? Category, string? LatestVersion,
    long DownloadCount, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, bool CanEdit, bool CanPublish);
public record PublishDTO(string Version, string SchemaVersion, JsonElement Config);
public record VersionDTO(Guid Id, Guid ServiceId, string Version, string SchemaVersion, DateTimeOffset CreatedAt);
public record VersionDetailDTO(Guid Id, Guid ServiceId, string Version, string SchemaVersion,
    DateTimeOffset CreatedAt, JsonElement Config);
public record RecipeDTO(string ServiceName, string Version, string SchemaVersion, JsonElement Config);
public record RankingDTO(Guid ServiceId, string Name, string? LatestVersion, long DownloadCount);
public record StatsDTO(Guid ServiceId, long Downloads7d, long Downloads30d, long DownloadsAll);
