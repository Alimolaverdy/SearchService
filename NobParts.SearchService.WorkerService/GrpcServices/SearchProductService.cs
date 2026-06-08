using Grpc.Core;
using NobParts.SearchService.WorkerService.Helpers;
using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Services;

namespace NobParts.SearchService.WorkerService.GrpcServices
{
    public class SearchProductService : SearchProduct.SearchProductBase
    {
        #region Fields

        private readonly ElasticSearchService _elasticsearchService;

        #endregion

        #region Ctor

        public SearchProductService(ElasticSearchService elasticsearchService)
        {
            _elasticsearchService = elasticsearchService;
        }

        #endregion

        #region Methods

        public override async Task<ProductSearchResultList> SearchProducts(ProductSearchRequest request, ServerCallContext context)
        {
            var searchResult = new ProductSearchResultList();

            var normalizedSearchTerm = StringNormalizer.NormalizePersianText(request.SearchTerm);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                await _elasticsearchService.LogSearchTermAsync(normalizedSearchTerm);

            var documentResult = await _elasticsearchService.SearchProductsAsync(request.IndexName, normalizedSearchTerm, request.SearchFuzzyIfReusltIsEmpty, request.ProductTypeId, request.CategoryIds, request.ManufacturerIds, request.Sku, request.Published, request.PageIndex, request.PageSize);

            try
            {
                searchResult.Products.AddRange(documentResult.Documents.Select(s => new ProductSearchResult
                {
                    Id = s.Id,
                    Name = s.Name,
                    ProductUrl = s.SeName,
                    ProductPictureUrl = s.Pictures?.FirstOrDefault()?.ImageUrl ?? string.Empty,
                }).ToList());

                searchResult.TotalCount = documentResult.Total;
            }
            catch (Exception ex)
            {

            }

            return searchResult;
        }
        #endregion
    }
}
