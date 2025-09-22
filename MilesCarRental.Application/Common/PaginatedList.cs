namespace MilesCarRental.Application.Common;

/// <summary>
/// Contenedor para respuestas paginadas con metadatos.
/// </summary>
public sealed class PaginatedList<T>
{
    public IReadOnlyList<T> Items { get; }
    public int PageIndex { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages { get; }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public PaginatedList(IEnumerable<T> items, int pageIndex, int pageSize, int totalCount)
    {
        Items = items.ToList();
        PageIndex = Math.Max(1, pageIndex);
        PageSize = Math.Max(1, pageSize);
        TotalCount = Math.Max(0, totalCount);
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public static PaginatedList<T> Empty(int pageIndex, int pageSize) =>
        new(Array.Empty<T>(), pageIndex, pageSize, 0);
}
