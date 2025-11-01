namespace Countries.Core.Dtos
{
    public record PaginatedResponseDto<T>(
        List<T>? Values,
        int PageNumber,
        int PageSize,
        int TotalCount
    );
}
