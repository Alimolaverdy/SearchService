using Grpc.Core;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using NobParts.SearchService.WorkerService.EventStrategies.Categories;
using NobParts.SearchService.WorkerService.EventStrategies.Manufacturers;
using NobParts.SearchService.WorkerService.EventStrategies.Pictures;
using NobParts.SearchService.WorkerService.EventStrategies.Products;
using NobParts.SearchService.WorkerService.EventStrategies.ProductTags;
using NobParts.SearchService.WorkerService.EventStrategies.SpecificationAttributeOptions;
using NobParts.SearchService.WorkerService.GrpcServices;
using NobParts.SearchService.WorkerService.Helpers;
using NobParts.SearchService.WorkerService.Models;
using NobParts.SearchService.WorkerService.Models.Events.ProductCategories;
using NobParts.SearchService.WorkerService.Models.Events.ProductManufacturers;
using NobParts.SearchService.WorkerService.Models.Events.ProductPictures;
using NobParts.SearchService.WorkerService.Models.Events.ProductSpecificationAttributes;
using NobParts.SearchService.WorkerService.Models.Events.ProductTags;
using NobParts.SearchService.WorkerService.Services;
using NobParts.SearchService.WorkerService.Settings;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Diagnostics;
using System.Text;

namespace NobParts.SearchService.WorkerService
{
    public class Worker : BackgroundService
    {
        #region Fields

        private readonly ILogger<Worker> _logger;
        private readonly RabbitMQSettings _rabbitMQSettings;
        private readonly Server _grpcServer;
        private readonly ProductEventStrategyResolver _productIndexStrategyResolver;
        private readonly ProductTagEventStrategyResolver _productTagIndexStrategyResolver;
        private readonly ManufacturerEventStrategyResolver _manufacturerIndexStrategyResolver;
        private readonly SpecificationAttributeOptionEventStrategyResolver _specificationAttributeOptionIndexStrategyResolver;
        private readonly PictureEventStrategyResolver _pictureIndexStrategyResolver;
        private readonly CategoryEventStrategyResolver _categoryIndexStrategyResolver;

        #endregion

        #region Ctor

        public Worker(ILogger<Worker> logger,
                      IOptions<RabbitMQSettings> rabbitMQSettings,
                      ProductEventStrategyResolver productIndexStrategyResolver,
                      ElasticSearchService elasticSearchService,
                      ProductTagEventStrategyResolver productTagIndexStrategyResolver,
                      ManufacturerEventStrategyResolver manufacturerIndexStrategyResolver,
                      SpecificationAttributeOptionEventStrategyResolver specificationAttributeOptionIndexStrategyResolver,
                      PictureEventStrategyResolver pictureIndexStrategyResolver,
                      CategoryEventStrategyResolver categoryIndexStrategyResolver)
        {

            _grpcServer = new Server
            {
                Services = { SearchProduct.BindService(new SearchProductService(elasticSearchService)) },
                Ports = { new ServerPort("localhost", 5002, ServerCredentials.Insecure) }
            };

            _logger = logger;
            _rabbitMQSettings = rabbitMQSettings.Value;
            _productIndexStrategyResolver = productIndexStrategyResolver;
            _productTagIndexStrategyResolver = productTagIndexStrategyResolver;
            _manufacturerIndexStrategyResolver = manufacturerIndexStrategyResolver;
            _specificationAttributeOptionIndexStrategyResolver = specificationAttributeOptionIndexStrategyResolver;
            _pictureIndexStrategyResolver = pictureIndexStrategyResolver;
            _categoryIndexStrategyResolver = categoryIndexStrategyResolver;
        }

        #endregion

        #region Methods

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {

                //DebugMode();

                _grpcServer.Start();

                var connectionFactory = new ConnectionFactory
                {
                    HostName = _rabbitMQSettings.HostName,
                    UserName = _rabbitMQSettings.Username,
                    Password = _rabbitMQSettings.Password,
                    VirtualHost = _rabbitMQSettings.VirtualHost,
                };


                var connection = await connectionFactory.CreateConnectionAsync();
                var channel = await connection.CreateChannelAsync();

                await ProductConsumersAsync(channel);
                await ProductTagConsumers(channel);
                await SpecificationAttributeOptionConsumers(channel);
                await ManufacturerConsumers(channel);
                await PictureConsumers(channel);
                await CategoryConsumers(channel);
                // Your initialization code
            }
            catch (Exception ex)
            {
                // Log the error to a file or logging framework
                File.WriteAllText("C:\\SearchServiceLogs.txt", ex.ToString());
                throw;
            }
        }

        private async Task ProductConsumersAsync(IChannel channel)
        {
            await Task.Run(async () =>
              {
                  var consumer = new AsyncEventingBasicConsumer(channel);

                  consumer.ReceivedAsync += async (model, ea) =>
                  {
                      var body = ea.Body.ToArray();
                      var message = Encoding.UTF8.GetString(body);


                      var productEvent = JsonConvert.DeserializeObject<ProductEventModel>(message);
                      message = StringNormalizer.NormalizePersianText(message);

                      var normalizedProductEvent = JsonConvert.DeserializeObject<ProductEventModel>(message);

                      if (normalizedProductEvent.Products != null)
                          foreach (var product in normalizedProductEvent.Products)
                              product.SeName = productEvent.Products.FirstOrDefault(f => f.Id == product.Id)?.SeName;

                      var strategy = _productIndexStrategyResolver.GetStrategy(normalizedProductEvent.EventType);

                      await strategy.HandleAsync(normalizedProductEvent.Products, normalizedProductEvent.IndexName);
                  };

                  await channel.BasicConsumeAsync(WorkerService.Infrastructure.Constants.PRODUCT_QUEUE_NAME, autoAck: true, consumer: consumer);
              });
        }

        private async Task ProductTagConsumers(IChannel channel)
        {
            await Task.Run(async () =>
            {
                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    message = StringNormalizer.NormalizePersianText(message);

                    var productEvent = JsonConvert.DeserializeObject<ProductTagEventModel>(message);

                    var strategy = _productTagIndexStrategyResolver.GetStrategy(productEvent.EventType);

                    await strategy.HandleAsync(productEvent.ProductTag, productEvent.IndexName);
                };

                await channel.BasicConsumeAsync(WorkerService.Infrastructure.Constants.PRODUCT_TAG_QUEUE_NAME, autoAck: true, consumer: consumer);

            });
        }

        private async Task SpecificationAttributeOptionConsumers(IChannel channel)
        {
            await Task.Run(async () =>
            {
                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    message = StringNormalizer.NormalizePersianText(message);

                    var productEvent = JsonConvert.DeserializeObject<ProductSpecificationAttributeEventModel>(message);

                    var strategy = _specificationAttributeOptionIndexStrategyResolver.GetStrategy(productEvent.EventType);

                    await strategy.HandleAsync(productEvent.SpecificationAttributeOption, productEvent.IndexName, productEvent.ProductId);
                };

                await channel.BasicConsumeAsync(WorkerService.Infrastructure.Constants.SPECIFICATION_ATTRIBUTE_OPTION_QUEUE_NAME, autoAck: true, consumer: consumer);
            });
        }

        private async Task ManufacturerConsumers(IChannel channel)
        {
            await Task.Run(async () =>
            {
                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    message = StringNormalizer.NormalizePersianText(message);

                    var productEvent = JsonConvert.DeserializeObject<ProductManufacturerEventModel>(message);

                    var strategy = _manufacturerIndexStrategyResolver.GetStrategy(productEvent.EventType);

                    await strategy.HandleAsync(productEvent.Manufacturer, productEvent.IndexName, productEvent.ProductId);
                };

                await channel.BasicConsumeAsync(WorkerService.Infrastructure.Constants.MANUFACTURER_QUEUE_NAME, autoAck: true, consumer: consumer);
            });
        }

        private async Task PictureConsumers(IChannel channel)
        {
            await Task.Run(async () =>
            {
                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    message = StringNormalizer.NormalizePersianText(message);

                    var productEvent = JsonConvert.DeserializeObject<ProductPictureEventModel>(message);

                    var strategy = _pictureIndexStrategyResolver.GetStrategy(productEvent.EventType);

                    await strategy.HandleAsync(productEvent.Picture, productEvent.IndexName);
                };

                await channel.BasicConsumeAsync(WorkerService.Infrastructure.Constants.PICTURE_QUEUE_NAME, autoAck: true, consumer: consumer);
            });
        }

        private async Task CategoryConsumers(IChannel channel)
        {
            await Task.Run(async () =>
            {
                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    message = StringNormalizer.NormalizePersianText(message);

                    var productCategoryEvent = JsonConvert.DeserializeObject<ProductCategoryEventModel>(message);

                    var strategy = _categoryIndexStrategyResolver.GetStrategy(productCategoryEvent.EventType);

                    await strategy.HandleAsync(productCategoryEvent.Category, productCategoryEvent.IndexName, productCategoryEvent.ProductId);
                };

                await channel.BasicConsumeAsync(WorkerService.Infrastructure.Constants.CATEGORY_QUEUE_NAME, autoAck: true, consumer: consumer);
            });
        }
        #endregion

        [Conditional("DEBUG_SERVICE")]
        private static void DebugMode()
        {
            Debugger.Break();
        }

    }
}
