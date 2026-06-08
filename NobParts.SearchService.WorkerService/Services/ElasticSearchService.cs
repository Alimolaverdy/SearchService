using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Elastic.Transport;
using Microsoft.Extensions.Options;
using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Settings;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace NobParts.SearchService.WorkerService.Services
{
    public class ElasticSearchService
    {
        #region Fields

        private ElasticsearchClient _elasticSearchClient;
        private ElasticSearchSettings _elasticSearchSettings;
        private LogSearchTermSettings _logSearchTermSettings;


        #endregion

        #region Ctor

        public ElasticSearchService(IOptions<ElasticSearchSettings> elasticSearchSettings, IOptions<LogSearchTermSettings> logSearchTermSettings)
        {
            _elasticSearchSettings = elasticSearchSettings.Value;
            _logSearchTermSettings = logSearchTermSettings.Value;

            var settings = new ElasticsearchClientSettings(new Uri(_elasticSearchSettings.HostName))
                .Authentication(new BasicAuthentication(_elasticSearchSettings.Username, _elasticSearchSettings.Password));

            _elasticSearchClient = new ElasticsearchClient(settings);
        }

        #endregion

        #region Methods

        #region Product

        public async Task CreateProductMappingAsync(string indexName)
        {
            var createIndexResponse = await _elasticSearchClient.Indices.CreateAsync<ProductDocumentModel>(c => c
                .Index(indexName)
                .Mappings(m => m
                    .Properties(p => p
                        .FloatNumber(f => f.AdditionalShippingCharge)
                        .Boolean(b => b.AllowAddingOnlyExistingAttributeCombinations)
                        .Boolean(b => b.AllowBackInStockSubscriptions)
                        .Boolean(b => b.AllowCustomerReviews)
                        .LongNumber(l => l.ApprovedRatingSum)
                        .LongNumber(l => l.ApprovedTotalReviews)
                        //.Boolean(b => b.AutomaticallyAddRequiredProducts)
                        .Boolean(b => b.AvailableForPreOrder)
                        .LongNumber(l => l.BackorderModeId)
                        .FloatNumber(f => f.BasepriceAmount)
                        .FloatNumber(f => f.BasepriceBaseAmount)
                        .LongNumber(l => l.BasepriceBaseUnitId)
                        .Boolean(b => b.BasepriceEnabled)
                        .LongNumber(l => l.BasepriceUnitId)
                        .Boolean(b => b.CallForPrice)
                        .Date(d => d.CreatedOnUtc)
                        .Boolean(b => b.CustomerEntersPrice)
                        .Boolean(b => b.Deleted)
                        .LongNumber(l => l.DeliveryDateId)
                        .Boolean(b => b.DisableBuyButton)
                        .Boolean(b => b.DisableWishlistButton)
                        .LongNumber(l => l.DisplayOrder)
                        .Boolean(b => b.DisplayStockAvailability)
                        .Boolean(b => b.DisplayStockQuantity)
                        .LongNumber(l => l.DownloadActivationTypeId)
                        .LongNumber(l => l.DownloadId)
                        .Text(t => t.FullDescription)
                        //.LongNumber(l => l.GiftCardTypeId)
                        .Boolean(b => b.HasDiscountsApplied)
                        .Boolean(b => b.HasSampleDownload)
                        .Boolean(b => b.HasTierPrices)
                        .Boolean(b => b.HasUserAgreement)
                        .FloatNumber(f => f.Height)
                        .LongNumber(l => l.Id)
                        .Boolean(b => b.IsDownload)
                        .Boolean(b => b.IsFreeShipping)
                        .Boolean(b => b.IsGiftCard)
                        .Boolean(b => b.IsRecurring)
                        .Boolean(b => b.IsRental)
                        .Boolean(b => b.IsShipEnabled)
                        .Boolean(b => b.IsTaxExempt)
                        .Boolean(b => b.IsTelecommunicationsOrBroadcastingOrElectronicServices)
                        .FloatNumber(f => f.Length)
                        .Boolean(b => b.LimitedToStores)
                        .LongNumber(l => l.LowStockActivityId)
                        .LongNumber(l => l.ManageInventoryMethodId)
                        .Nested(n => n.Manufacturers, x => x.Properties(bb => bb.Keyword("name")
                                                                                .LongNumber("id")
                                                                                .Boolean("deleted")
                                                                                .Boolean("published")))

                        .Nested(n => n.Categories, x => x.Properties(bb => bb.Keyword("name")
                                                                                .LongNumber("id")
                                                                                .Boolean("deleted")
                                                                                .Boolean("published")))
                        .Boolean(b => b.MarkAsNew)
                        .LongNumber(l => l.MaxNumberOfDownloads)
                        .FloatNumber(f => f.MaximumCustomerEnteredPrice)
                        .Text(t => t.MetaDescription)
                        .Text(t => t.MetaTitle)
                        .LongNumber(l => l.MinStockQuantity)
                        .FloatNumber(f => f.MinimumCustomerEnteredPrice)
                        .Text(t => t.Name)
                        .LongNumber(l => l.NotApprovedRatingSum)
                        .LongNumber(l => l.NotApprovedTotalReviews)
                        .Boolean(b => b.NotReturnable)
                        .LongNumber(l => l.NotifyAdminForQuantityBelow)
                        .FloatNumber(f => f.OldPrice)
                        .LongNumber(l => l.OrderMaximumQuantity)
                        .LongNumber(l => l.OrderMinimumQuantity)
                        .LongNumber(l => l.ParentGroupedProductId)
                        .FloatNumber(f => f.Price)
                        .LongNumber(l => l.ProductAvailabilityRangeId)
                        .FloatNumber(f => f.ProductCost)
                        .Nested(n => n.Pictures)
                        .Nested(n => n.ProductTags, x => x.Properties(bb => bb.Keyword("name")
                                                                            .LongNumber("id")))
                        .LongNumber(l => l.ProductTemplateId)
                        .LongNumber(l => l.ProductTypeId)
                        .Boolean(b => b.Published)
                        .LongNumber(l => l.RecurringCycleLength)
                        .LongNumber(l => l.RecurringCyclePeriodId)
                        .LongNumber(l => l.RecurringTotalCycles)
                        .LongNumber(l => l.RentalPriceLength)
                        .LongNumber(l => l.RentalPricePeriodId)
                        .Boolean(l => l.RequireOtherProducts)
                        .LongNumber(l => l.SampleDownloadId)
                        .Text(t => t.SeName)
                        .Boolean(b => b.ShipSeparately)
                        .Text(t => t.ShortDescription)
                        .Boolean(b => b.ShowOnHomepage)
                        .Text(t => t.Sku)
                        .Nested(n => n.SpecificationAttributeOptions, x => x.Properties(bb => bb.Keyword("name")
                                                                            .LongNumber("id")
                                                                            .LongNumber("specificationAttributeId")))

                        .LongNumber(l => l.StockQuantity)
                        .Boolean(b => b.SubjectToAcl)
                        .LongNumber(l => l.TaxCategoryId)
                        .Boolean(b => b.UnlimitedDownloads)
                        .Date(d => d.UpdatedOnUtc)
                        .Boolean(b => b.UseMultipleWarehouses)
                        .LongNumber(l => l.VendorId)
                        .Boolean(b => b.VisibleIndividually)
                        .LongNumber(l => l.WarehouseId)
                        .FloatNumber(f => f.Weight)
                        .FloatNumber(f => f.Width)
                    )
                )
            );
        }

        public async Task BulkIndexProductsAsync(List<ProductDocumentModel> products, string indexName)
        {
            var response = await _elasticSearchClient.BulkAsync(b => b.Index(indexName).IndexMany(products));
        }

        public async Task IndexProductAsync(ProductDocumentModel product, string indexName)
        {

            var indexRequest = new IndexRequest<ProductDocumentModel>(product, index: indexName);

            var response = await _elasticSearchClient.IndexAsync(indexRequest);

        }

        public async Task UpdateProductAsync(ProductDocumentModel product, string indexName)
        {
            var response = await _elasticSearchClient.UpdateAsync<ProductDocumentModel, object>(product.Id, u => u.Index(indexName).Doc(product));
        }

        public async Task DeleteProductAsync(int productId, string indexName)
        {
            var deleteResponse = await _elasticSearchClient.DeleteAsync<dynamic>(productId, d => d.Index(indexName));
        }

        public async Task DeleteAllProductsAsync(string indexName)
        {
            var deleteIndexRequest = new DeleteIndexRequest(indexName);
            await _elasticSearchClient.Indices.DeleteAsync(deleteIndexRequest);

            var matchAll = new MatchAllQuery();

            var deleteResponse = await _elasticSearchClient.DeleteByQueryAsync<dynamic>(d => d.Indices(indexName)
                                                                                              .Query(new MatchAllQuery()));
        }

        public async Task<SearchResponse<ProductDocumentModel>> SearchProductsAsync(string indexName, string searchTerm, bool searchFuzzyIfReusltIsEmpty = false, int? productTypeId = null, IList<int> categoryIds = null, IList<int> manufacturerIds = null, string sku = "", bool? published = null, int? pageIndex = 0, int? pageSize = 200)
        {
            try
            {
                BoolQuery boolQuery = null;

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    boolQuery = new();
                    boolQuery.Should = new List<Query>();

                    var terms = searchTerm.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);

                    //boolQuery.Should.Add(new MatchQuery(new Field("name"))
                    //{
                    //    Query = searchTerm,
                    //    Operator = Operator.And,
                    //    Boost = 5
                    //});

                    foreach (var term in terms)
                    {


                        boolQuery.Should.Add(new WildcardQuery(new Field("name"))
                        {
                            Value = $"*{term}*",
                            Boost = 3,
                        });
                    }
                }

                var from = pageIndex * pageSize;

                var wildCardSearchResponse = await _elasticSearchClient.SearchAsync<ProductDocumentModel>(s => s
                    .Indices(indexName)
                    .Size(pageSize)
                    .From(from)
                    .Query(q => q
                        .FunctionScore(fs => fs
                            .Query(fq => fq
                                .Bool(m => m
                                    .Should(
                                        bq =>
                                        {
                                            if (boolQuery != null)
                                                bq.Bool(boolQuery);
                                            else
                                                bq.MatchAll(new MatchAllQuery());
                                        },
                                        //bq =>
                                        //{
                                        //    if (!string.IsNullOrWhiteSpace(searchTerm))
                                        //    {
                                        //        bq.Nested(n => n.Path("productTags")
                                        //            .Query(nq => nq.Wildcard(new WildcardQuery(new Field("productTags.name"))
                                        //            {
                                        //                Value = $"*{searchTerm}*",
                                        //                Boost = .5f
                                        //            })));
                                        //    }
                                        //    else
                                        //    {
                                        //        bq.Nested(n => n.Path("productTags")
                                        //            .Query(new MatchAllQuery()));
                                        //    }
                                        //},
                                        bq =>
                                        {
                                            if (!string.IsNullOrWhiteSpace(searchTerm))
                                            {
                                                bq.Nested(n => n.Path("manufacturers")
                                                    .Query(nq => nq.Wildcard(new WildcardQuery(new Field("manufacturers.name"))
                                                    {
                                                        Value = $"*{searchTerm}*",
                                                        Boost = .5f
                                                    })));
                                            }
                                            else
                                            {
                                                bq.MatchAll(new MatchAllQuery());
                                            }
                                        }
                                        //,
                                        //bq =>
                                        //{
                                        //    if (!string.IsNullOrWhiteSpace(searchTerm))
                                        //    {
                                        //        bq.Nested(n => n.Path("specificationAttributeOptions")
                                        //        .Query(nq => nq.Wildcard(new WildcardQuery(new Field("specificationAttributeOptions.name"))
                                        //        {
                                        //            Value = $"*{searchTerm}*",
                                        //            Boost = .5f
                                        //        })));
                                        //    }
                                        //    else
                                        //    {
                                        //        bq.Nested(n => n.Path("specificationAttributeOptions")
                                        //          .Query(new MatchAllQuery()));
                                        //    }
                                        //}
                                    )
                                    .MinimumShouldMatch(1)
                                    .Filter(
                                        f =>
                                        {
                                            if (manufacturerIds != null && manufacturerIds.Any())
                                                f.Nested(n => n.Path(x => x.Manufacturers).Query(nq => nq.Terms(t => t.Field("manufacturers.id").Terms(new TermsQueryField(manufacturerIds.Select(id => (FieldValue)id).ToList())))));
                                            else
                                                f.MatchAll(new MatchAllQuery());
                                        },
                                        f =>
                                        {
                                            if (categoryIds != null && categoryIds.Any())
                                                f.Nested(n => n.Path(x => x.Categories).Query(nq => nq.Terms(t => t.Field("categories.id").Terms(new TermsQueryField(categoryIds.Select(id => (FieldValue)id).ToList())))));
                                            else
                                                f.MatchAll(new MatchAllQuery());
                                        },
                                        f =>
                                        {
                                            if (!string.IsNullOrWhiteSpace(sku))
                                                f.Term(t => t.Field(p => p.Sku).Value(sku));
                                            else
                                                f.MatchAll(new MatchAllQuery());
                                        },
                                        f =>
                                        {
                                            if (published.HasValue)
                                                f.Term(t => t.Field(p => p.Published).Value(published.Value));
                                            else
                                                f.MatchAll(new MatchAllQuery());
                                        },
                                        f =>
                                        {
                                            f.Term(t => t.Field(p => p.Deleted).Value(false));
                                        },
                                        f =>
                                        {
                                            if (productTypeId.HasValue)
                                                f.Term(t => t.Field(x => x.ProductTypeId).Value(productTypeId.Value));
                                            else
                                                f.MatchAll(new MatchAllQuery());
                                        })
                                )
                            )
                            .Functions(f =>
                            {
                                if (!string.IsNullOrWhiteSpace(searchTerm))
                                {
                                    f.ScriptScore(ss => ss
                                       .Script(new Script
                                       {
                                           Source = @"
                                                       String name = params['_source']['name'];
                                                       double score = 0;
                                                       for (term in params['terms']) {
                                                           int pos = name.indexOf(term);
                                                           if (pos >= 0) {
                                                               score += 1.0 / (pos + 1);
                                                           }
                                                       }
                                                       return score;
                                                   ",
                                           Params = new Dictionary<string, object>
                                           {
                                                { "terms", searchTerm.Split(" ") }
                                           }
                                       })
                                   );
                                }
                                else
                                {
                                    f.ScriptScore(ss => ss
                                                           .Script(new Script
                                                           {
                                                               Source = @"return 1.0;"
                                                           })
                                                        );
                                }

                            })
                            .BoostMode(FunctionBoostMode.Sum)
                        )
                    )
                    .Collapse(c => c.Field(f => f.Id))
                );

                if (wildCardSearchResponse.Hits.Count > 0)
                    return wildCardSearchResponse;
                else if (wildCardSearchResponse.Hits.Count() == 0 && searchFuzzyIfReusltIsEmpty)
                {
                    //if (!string.IsNullOrWhiteSpace(searchTerm))
                    //{
                    boolQuery = new();

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        boolQuery = new();
                        boolQuery.Should = new List<Query>();

                        var terms = searchTerm.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);


                        foreach (var term in terms)
                        {
                            boolQuery.Should.Add(new FuzzyQuery(new Field("name"))
                            {
                                Value = term,
                                Fuzziness = new Fuzziness(2),
                                PrefixLength = 0,
                                Boost = 1
                            });
                        }
                        //}
                        //boolQuery.Should = new List<Query>();

                        //var terms = searchTerm.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);


                        //foreach (var term in terms)
                        //{
                        //    boolQuery.Should.Add(new FuzzyQuery(new Field("name"))
                        //    {
                        //        Value = term,
                        //        Fuzziness = new Fuzziness(2),
                        //        PrefixLength = 0,
                        //        Boost = 1
                        //    });
                        //}


                        //var terms = searchTerm.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);

                        //boolQuery.Should = new List<Query>();

                        //foreach (var term in terms)
                        //{
                        //    boolQuery.Should.Add(new FuzzyQuery(new Field("name"))
                        //    {
                        //        Value = term,
                        //        Fuzziness = new Fuzziness(2),
                        //        PrefixLength = 0,
                        //        Boost = 1
                        //    });
                        //}
                    }

                    var fuzzySearchResponse = await _elasticSearchClient.SearchAsync<ProductDocumentModel>(s => s.Indices(indexName)
                                                                                                                  .Size(pageSize)
                                                                                                                  .From(from)
                                                                                                                  .Query(q => q
                                                                                                                  .Bool(m => m.Should(s => s.Bool(boolQuery),
                                                                                                                        m =>
                                                                                                                        {
                                                                                                                            if (!string.IsNullOrWhiteSpace(searchTerm))
                                                                                                                            {
                                                                                                                                m.Nested(n => n.Path("productTags")
                                                                                                                                                     .Query(nq => nq.Fuzzy(new FuzzyQuery(new Field("productTags.name"))
                                                                                                                                                     {
                                                                                                                                                         Value = searchTerm,
                                                                                                                                                         Fuzziness = new Fuzziness(2),
                                                                                                                                                         PrefixLength = 3,
                                                                                                                                                         Boost = .5f
                                                                                                                                                     })));
                                                                                                                            }
                                                                                                                            else
                                                                                                                            {
                                                                                                                                m.Nested(n => n.Path("productTags")
                                                                                                                                                       .Query(new MatchAllQuery()));
                                                                                                                            }
                                                                                                                        },

                                                                                                                        m =>
                                                                                                                        {
                                                                                                                            if (!string.IsNullOrWhiteSpace(searchTerm))
                                                                                                                            {
                                                                                                                                m.Nested(n => n.Path("manufacturers")
                                                                                                                                                     .Query(nq => nq.Fuzzy(new FuzzyQuery(new Field("manufacturers.name"))
                                                                                                                                                     {
                                                                                                                                                         Value = searchTerm,
                                                                                                                                                         Fuzziness = new Fuzziness(2),
                                                                                                                                                         PrefixLength = 3,
                                                                                                                                                         Boost = .5f
                                                                                                                                                     })));
                                                                                                                            }
                                                                                                                            else
                                                                                                                            {
                                                                                                                                m.Nested(n => n.Path("manufacturers")
                                                                                                                                                     .Query(new MatchAllQuery()));
                                                                                                                            }
                                                                                                                        },

                                                                                                                        m => m.Nested(n =>
                                                                                                                        {
                                                                                                                            if (!string.IsNullOrWhiteSpace(searchTerm))
                                                                                                                            {
                                                                                                                                n.Path("specificationAttributeOptions")
                                                                                                                                                 .Query(nq => nq.Fuzzy(new FuzzyQuery(new Field("specificationAttributeOptions.name"))
                                                                                                                                                 {
                                                                                                                                                     Value = searchTerm,
                                                                                                                                                     Fuzziness = new Fuzziness(2),
                                                                                                                                                     PrefixLength = 3,
                                                                                                                                                     Boost = .5f
                                                                                                                                                 }));
                                                                                                                            }
                                                                                                                            else
                                                                                                                            {
                                                                                                                                n.Path("specificationAttributeOptions")
                                                                                                                                     .Query(new MatchAllQuery());
                                                                                                                            }
                                                                                                                        })
                                                                                                                        )
                                                                                                                  .MinimumShouldMatch(1)

                                                                                                                            .Filter(
                                                                                                                                    f =>
                                                                                                                                    {
                                                                                                                                        if (manufacturerIds != null && manufacturerIds.Any())
                                                                                                                                            f.Nested(n => n.Path(x => x.Manufacturers).Query(nq => nq.Terms(t => t.Field("manufacturers.id").Terms(new TermsQueryField(manufacturerIds.Select(id => (FieldValue)id).ToList())))));
                                                                                                                                        else
                                                                                                                                            f.Nested(n => n.Path(x => x.Manufacturers).Query(nq => nq.MatchAll(new MatchAllQuery()))); // MatchAll if manufacturerId is null
                                                                                                                                    },
                                                                                                                                    f =>
                                                                                                                                    {
                                                                                                                                        if (categoryIds != null && categoryIds.Any())
                                                                                                                                            f.Nested(n => n.Path(x => x.Categories).Query(nq => nq.Terms(t => t.Field("categories.id").Terms(new TermsQueryField(categoryIds.Select(id => (FieldValue)id).ToList())))));
                                                                                                                                        else
                                                                                                                                            f.Nested(n => n.Path(x => x.Categories).Query(nq => nq.MatchAll(new MatchAllQuery()))); // MatchAll if manufacturerId is null
                                                                                                                                    },
                                                                                                                                    f =>
                                                                                                                                    {
                                                                                                                                        if (!string.IsNullOrWhiteSpace(sku))
                                                                                                                                            f.Term(t => t.Field(p => p.Sku).Value(sku));
                                                                                                                                        else
                                                                                                                                            f.MatchAll(new MatchAllQuery());
                                                                                                                                    },
                                                                                                                                    f =>
                                                                                                                                    {
                                                                                                                                        if (published.HasValue)
                                                                                                                                            f.Term(t => t.Field(p => p.Published).Value(published.Value));
                                                                                                                                        else
                                                                                                                                            f.MatchAll(new MatchAllQuery());
                                                                                                                                    },
                                                                                                                                    f =>
                                                                                                                                    {
                                                                                                                                        f.Term(t => t.Field(p => p.Deleted).Value(false));
                                                                                                                                    },
                                                                                                                                    f =>
                                                                                                                                    {
                                                                                                                                        if (productTypeId.HasValue)
                                                                                                                                            f.Term(t => t.Field(x => x.ProductTypeId).Value(productTypeId.Value));
                                                                                                                                        else
                                                                                                                                            f.MatchAll(new MatchAllQuery());
                                                                                                                                    }

                                                                                                                  )))
                                                                                                                    .Collapse(c => c.Field(f => f.Id)));

                    return fuzzySearchResponse;
                }
            }
            catch (Exception e)
            {
            }

            return null;
        }

        public async Task LogSearchTermAsync(string searchTerm)
        {
            var indexName = _logSearchTermSettings.IndexName;

            var response = await _elasticSearchClient.GetAsync<SearchTerm>(searchTerm, g => g.Index(indexName));

            if (!response.Found)
            {
                var newTerm = new SearchTerm
                {
                    Term = searchTerm,
                    Count = 1,
                    LastSearchedAt = DateTime.Now
                };

                await _elasticSearchClient.IndexAsync(newTerm, i => i.Index(indexName).Id(searchTerm));
            }
            else
            {
                var existing = response.Source;
                existing.Count++;
                existing.LastSearchedAt = DateTime.Now;

                await _elasticSearchClient.IndexAsync(existing, i => i.Index(indexName).Id(searchTerm));
            }
        }

        #endregion

        #region ProductTag

        public async Task DeleteProductTagAsync(int productTagId)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices("products")
                .Query(q => q
                    .Nested(n => n
                        .Path("productTags")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("productTags.id")
                                .Value(productTagId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
            if (ctx._source.productTags != null) {
                ctx._source.productTags.removeIf(tag -> tag.id == params.tagId);
            }")
                    .Params(p => p
                        .Add("tagId", productTagId)
                    )
                )
            );
        }


        public async Task UpdateProductTagAsync(int productTagId, string newName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices("products")
                .Query(q => q
                    .Nested(n => n
                        .Path("productTags")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("productTags.id")
                                .Value(productTagId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
                            if (ctx._source.productTags != null) {
                                for (int i = 0; i < ctx._source.productTags.size(); i++) {
                                    if (ctx._source.productTags[i].id == params.tagId) {
                                        ctx._source.productTags[i].name = params.newName;
                                        break; // Exit the loop once the tag is found and updated
                                    }
                                }
                        }")
                    .Params(p => p
                        .Add("tagId", productTagId)
                        .Add("newName", newName)
                    )
                )
            );
        }
        #endregion

        #region Manufacturer

        public async Task DeleteManufacturerAsync(int manufacturerId, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                    .Nested(n => n
                        .Path("manufacturers")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("manufacturers.id")
                                .Value(manufacturerId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
            if (ctx._source.manufacturers != null) {
                ctx._source.manufacturers.removeIf(man -> man.id == params.manufacturerId);
            }")
                    .Params(p => p
                        .Add("manufacturerId", manufacturerId)
                    )
                )
            );
        }

        public async Task UpdateManufacturerAsync(int manufacturerId, string newName, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                    .Nested(n => n
                        .Path("manufacturers")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("manufacturers.id")
                                .Value(manufacturerId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
                            if (ctx._source.manufacturers != null) {
                                for (int i = 0; i < ctx._source.manufacturers.size(); i++) {
                                    if (ctx._source.manufacturers[i].id == params.manufacturerId) {
                                        ctx._source.manufacturers[i].name = params.newName;
                                        break; // Exit the loop once the tag is found and updated
                                    }
                                }
                        }")
                    .Params(p => p
                        .Add("manufacturerId", manufacturerId)
                        .Add("newName", newName)
                    )
                )
            );
        }

        public async Task AddManufacturerToProduct(int productId, ManufacturerDocumentModel manufacturer, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                     .Term(t => t
                         .Field("id") // Target the product by ID
                         .Value(productId)
                 ))
                .Script(s => s
                .Source(@"
                            if (ctx._source.manufacturers == null) {
                                ctx._source.manufacturers = [params.manufacturer];
                            } else {
                                boolean exists = false;
                                for (manufacturer in ctx._source.manufacturers) {
                                    if (manufacturer.id == params.manufacturer.Id) {
                                        exists = true;
                                        break;
                                    }
                                }
                                if (!exists) {
                                    ctx._source.manufacturers.add(params.manufacturer);
                                }
                            }
                        ")
                    .Params(p => p
                        .Add("manufacturer", manufacturer)
                    )
                )
            );
        }

        public async Task DeleteManufacturerFromProductAsync(int productId, int manufacturerId, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                     .Term(t => t
                         .Field("id") // Target the product by ID
                         .Value(productId)
                 ))
                .Script(s => s
                .Source(@"if (ctx._source.manufacturers != null) {
                            ctx._source.manufacturers.removeIf(man -> man.id == params.manufacturerId);
                            }
                        ")
                    .Params(p => p
                        .Add("manufacturerId", manufacturerId)
                    )
                )
            );
        }

        #endregion

        #region SpecificationAttributeOption

        public async Task DeleteSpecificationAttributeOptionAsync(int specificationAttributeOptionId, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                    .Nested(n => n
                        .Path("specificationAttributeOptions")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("specificationAttributeOptions.id")
                                .Value(specificationAttributeOptionId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
            if (ctx._source.specificationAttributeOptions != null) {
                ctx._source.specificationAttributeOptions.removeIf(sao -> sao.id == params.specificationAttributeOptionId);
            }")
                    .Params(p => p
                        .Add("specificationAttributeOptionId", specificationAttributeOptionId)
                    )
                )
            );
        }

        public async Task UpdateSpecificationAttributeOptionAsync(int specificationAttributeOptionId, string newName, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                    .Nested(n => n
                        .Path("specificationAttributeOptions")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("specificationAttributeOptions.id")
                                .Value(specificationAttributeOptionId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
                            if (ctx._source.specificationAttributeOptions != null) {
                                for (int i = 0; i < ctx._source.specificationAttributeOptions.size(); i++) {
                                    if (ctx._source.specificationAttributeOptions[i].id == params.specificationAttributeOptionId) {
                                        ctx._source.specificationAttributeOptions[i].name = params.newName;
                                        break; // Exit the loop once the tag is found and updated
                                    }
                                }
                        }")
                    .Params(p => p
                        .Add("specificationAttributeOptionId", specificationAttributeOptionId)
                        .Add("newName", newName)
                    )
                )
            );
        }

        public async Task AddSpecificationAttributeOptionToProductAsync(int productId, SpecificationAttributeOptionDocumentModel specificationAttributeOption, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                     .Term(t => t
                         .Field("id") // Target the product by ID
                         .Value(productId)
                 ))
                .Script(s => s
                .Source(@"
                            if (ctx._source.specificationAttributeOptions == null) {
                                ctx._source.specificationAttributeOptions = [params.specificationAttributeOptions];
                            } else {
                                boolean exists = false;
                                for (specificationAttributeOption in ctx._source.specificationAttributeOptions) {
                                    if (specificationAttributeOption.id == params.specificationAttributeOption.Id) {
                                        exists = true;
                                        break;
                                    }
                                }
                                if (!exists) {
                                    ctx._source.specificationAttributeOptions.add(params.specificationAttributeOption);
                                }
                            }
                        ")
                    .Params(p => p
                        .Add("specificationAttributeOption", specificationAttributeOption)
                    )
                )
            );
        }

        public async Task DeleteSpecificationAttributeOptionFromProductAsync(int productId, int specificationAttributeOptionId, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                     .Term(t => t
                         .Field("id") // Target the product by ID
                         .Value(productId)
                 ))
                .Script(s => s
                .Source(@"if (ctx._source.specificationAttributeOptions != null) {
                            ctx._source.specificationAttributeOptions.removeIf(sao -> sao.id == params.specificationAttributeOptionId);
                            }
                        ")
                    .Params(p => p
                        .Add("specificationAttributeOptionId", specificationAttributeOptionId)
                    )
                )
            );
        }

        #endregion

        #region Picture
        public async Task AddPictureToProductAsync(int productId, PictureDocumentModel picture, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                     .Term(t => t
                         .Field("id") // Target the product by ID
                         .Value(productId)
                 ))
                .Script(s => s
                .Source(@"
                            if (ctx._source.pictures == null) {
                                ctx._source.pictures = [params.picture];
                            } else {
                                boolean exists = false;
                                for (picture in ctx._source.pictures) {
                                    if (picture.id == params.picture.Id) {
                                        exists = true;
                                        break;
                                    }
                                }
                                if (!exists) {
                                    ctx._source.pictures.add(params.picture);
                                }
                            }
                        ")
                    .Params(p => p
                        .Add("picture", picture)
                    )
                )
            );
        }

        public async Task DeletePictureAsync(int pictureId, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices("products")
                .Query(q => q
                    .Nested(n => n
                        .Path(indexName)
                        .Query(nq => nq
                            .Term(t => t
                                .Field("pictures.id")
                                .Value(pictureId)
                            )
                        )
                    )
                )
                        .Script(s => s
                            .Source(@"
                    if (ctx._source.pictures != null) {
                        ctx._source.pictures.removeIf(pic -> pic.id == params.pictureId);
                    }")
                    .Params(p => p
                        .Add("pictureId", pictureId)
                    )
                )
            );
        }

        public async Task UpdatePictureAsync(int pictureId, string title, string alternateText, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                    .Nested(n => n
                        .Path("pictures")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("pictures.id")
                                .Value(pictureId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
                            if (ctx._source.pictures != null) {
                                for (int i = 0; i < ctx._source.pictures.size(); i++) {
                                    if (ctx._source.pictures[i].id == params.pictureId) {
                                        ctx._source.pictures[i].title = params.title;
                                        ctx._source.pictures[i].alternateText = params.alternateText;
                                        break; // Exit the loop once the tag is found and updated
                                    }
                                }
                        }")
                    .Params(p => p
                        .Add("pictureId", pictureId)
                        .Add("title", title)
                        .Add("alternateText", alternateText)
                    )
                )
            );
        }


        #endregion

        #region Category

        public async Task DeleteCategoryAsync(int categoryId, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                    .Nested(n => n
                        .Path("categories")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("categories.id")
                                .Value(categoryId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
            if (ctx._source.categories != null) {
                ctx._source.categories.removeIf(man -> man.id == params.categoryId);
            }")
                    .Params(p => p
                        .Add("categoryId", categoryId)
                    )
                )
            );
        }

        public async Task UpdateCategoryAsync(int categoryId, string newName, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                    .Nested(n => n
                        .Path("categories")
                        .Query(nq => nq
                            .Term(t => t
                                .Field("categories.id")
                                .Value(categoryId)
                            )
                        )
                    )
                )
                .Script(s => s
                    .Source(@"
                            if (ctx._source.categories != null) {
                                for (int i = 0; i < ctx._source.categories.size(); i++) {
                                    if (ctx._source.categories[i].id == params.categoryId) {
                                        ctx._source.categories[i].name = params.newName;
                                        break; // Exit the loop once the tag is found and updated
                                    }
                                }
                        }")
                    .Params(p => p
                        .Add("categoryId", categoryId)
                        .Add("newName", newName)
                    )
                )
            );
        }

        public async Task AddCategoryToProduct(int productId, CategoryDocumentModel category, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                     .Term(t => t
                         .Field("id") // Target the product by ID
                         .Value(productId)
                 ))
                .Script(s => s
                .Source(@"
                            if (ctx._source.categories == null) {
                                ctx._source.categories = [params.category];
                            } else {
                                boolean exists = false;
                                for (category in ctx._source.categories) {
                                    if (category.id == params.category.Id) {
                                        exists = true;
                                        break;
                                    }
                                }
                                if (!exists) {
                                    ctx._source.categories.add(params.category);
                                }
                            }
                        ")
                    .Params(p => p
                        .Add("category", category)
                    )
                )
            );
        }

        public async Task DeleteCategoryFromProductAsync(int productId, int categoryId, string indexName)
        {
            var response = await _elasticSearchClient.UpdateByQueryAsync<object>(u => u
                .Indices(indexName)
                .Query(q => q
                     .Term(t => t
                         .Field("id") // Target the product by ID
                         .Value(productId)
                 ))
                .Script(s => s
                .Source(@"if (ctx._source.categories != null) {
                            ctx._source.categories.removeIf(man -> man.id == params.categoryId);
                            }
                        ")
                    .Params(p => p
                        .Add("categoryId", categoryId)
                    )
                )
            );
        }

        #endregion

        #endregion
    }
}
