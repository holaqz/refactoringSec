using System.ComponentModel.DataAnnotations;

namespace Refactoring.Models.Pagination
{
    public class PaginationParams
    {
        private const int MaxPageSize = 100;
        private const int MinPageSize = 1;
        private const int DefaultPage = 0;
        private const int DefaultSize = 20;

        public int Page { get; set; } = DefaultPage;

        private int _size = DefaultSize;
        public int Size 
        { 
            get => _size;
            set => _size = Math.Max(MinPageSize, Math.Min(value, MaxPageSize));
        }

        public string? Search { get; set; }
        public string? SortBy { get; set; }

        public void Normalize()
        {
            Page = Math.Max(0, Page);
            Size = Math.Max(MinPageSize, Math.Min(Size, MaxPageSize));
        }

        public int Offset => Page * Size;
    }
}