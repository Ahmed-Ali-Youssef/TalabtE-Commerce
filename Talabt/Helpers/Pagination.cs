namespace Talabat.APIs.Helpers
{
    public record Pagination<T>(int Count , int PageIndex , int PageSize , IReadOnlyList<T> Data);
}
