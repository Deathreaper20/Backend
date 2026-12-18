namespace Backend.Services
{
    using Backend.DTO.Product_Categories;
    using MongoDB.Driver;

    public class ProductService
    {
        private readonly IMongoCollection<Product> _products;

        public ProductService(MongoService mongoService)
        {
            _products = mongoService.GetCollection<Product>("BabyStore", "Products");
        }


        public async Task<List<Product>> GetAllProducts()
        {
            return await _products.Find(_ => true).ToListAsync();
        }

        public async Task<List<Product>> GetBestSellers()
        {
            return await _products
                .Find(x => x.BestSeller)
                .SortByDescending(x => x.ReviewCount)
                .ToListAsync();
        }

        public async Task<List<Product>> GetNewArrivals()
        {
            return await _products
                .Find(x => x.NewArrival)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Product>> GetSaleProducts()
        {
            return await _products
                .Find(x => x.Sale)
                .ToListAsync();
        }

        public async Task<List<Product>> GetOfferProducts()
        {
            return await _products
                .Find(x => x.Offer)
                .ToListAsync();
        }

        public async Task BulkInsert(List<Product> products)
        {
            await _products.InsertManyAsync(products);
        }

        public async Task<PagedResponse<Product>> GetProducts(ProductFilterRequest request)
        {
            var filterBuilder = Builders<Product>.Filter;

            var filters = new List<FilterDefinition<Product>>();

            filters.Add(filterBuilder.Eq(x => x.Availability, true));
            if (request.Id != null && request.Id.Any())
            {
                filters.Add(filterBuilder.In(x => x.Id, request.Id));
            }

            if (!string.IsNullOrEmpty(request.Category))
            {
                filters.Add(filterBuilder.Eq(
                    x => x.Category,
                    request.Category));
            }

            if (!string.IsNullOrEmpty(request.SubCategory))
            {
                filters.Add(filterBuilder.Eq(
                    x => x.SubCategory,
                    request.SubCategory));
            }

            if (!string.IsNullOrEmpty(request.Brand))
            {
                filters.Add(filterBuilder.Eq(
                    x => x.Brand,
                    request.Brand));
            }

            if (!string.IsNullOrEmpty(request.AgeGroup))
            {
                filters.Add(filterBuilder.Eq(
                    x => x.AgeGroup,
                    request.AgeGroup));
            }

            if (request.MinPrice.HasValue)
            {
                filters.Add(filterBuilder.Gte(
                    x => x.DiscountPrice,
                    request.MinPrice.Value));
            }

            if (request.MaxPrice.HasValue)
            {
                filters.Add(filterBuilder.Lte(
                    x => x.DiscountPrice,
                    request.MaxPrice.Value));
            }

            switch (request.Type?.ToLower())
            {
                case "bestseller":
                    filters.Add(filterBuilder.Eq(
                        x => x.BestSeller,
                        true));
                    break;

                case "newarrival":
                    filters.Add(filterBuilder.Eq(
                        x => x.NewArrival,
                        true));
                    break;

                case "sale":
                    filters.Add(filterBuilder.Eq(
                        x => x.Sale,
                        true));
                    break;

                case "offer":
                    filters.Add(filterBuilder.Eq(
                        x => x.Offer,
                        true));
                    break;
            }

            var filter = filters.Count > 0
                ? filterBuilder.And(filters)
                : filterBuilder.Empty;

            var query = _products.Find(filter);

            switch (request.SortBy?.ToLower())
            {
                case "priceasc":
                    query = query.SortBy(x => x.DiscountPrice);
                    break;

                case "pricedesc":
                    query = query.SortByDescending(x => x.DiscountPrice);
                    break;

                case "rating":
                    query = query.SortByDescending(x => x.Rating);
                    break;

                case "newest":
                    query = query.SortByDescending(x => x.CreatedDate);
                    break;

                case "review":
                    query = query.SortByDescending(x => x.ReviewCount);
                    break;

                default:
                    query = query.SortByDescending(x => x.Featured);
                    break;
            }

            var totalRecords =
                await _products.CountDocumentsAsync(filter);

            var products = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Limit(request.PageSize)
                .ToListAsync();

            return new PagedResponse<Product>
            {
                TotalRecords = totalRecords,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages =
                    (int)Math.Ceiling(
                        totalRecords /
                        (double)request.PageSize),
                Data = products
            };
        }
    }
}
