namespace Backend.DTO.Product_Categories
{
    public class ProductFilterRequest
    {
        public List<int>? Id { get; set; }
        public string? Type { get; set; }

        public string? Category { get; set; }

        public string? SubCategory { get; set; }

        public string? Brand { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public string? AgeGroup { get; set; }

        public bool? BestSeller { get; set; }

        public bool? NewArrival { get; set; }

        public bool? Sale { get; set; }

        public bool? Offer { get; set; }

        public string? SortBy { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }

    public class PagedResponse<T>
    {
        public long TotalRecords { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }

        public IEnumerable<T> Data { get; set; } = new List<T>();
    }
}
