using Microsoft.Extensions.Options;
using NobParts.SearchService.WorkerService;
using NobParts.SearchService.WorkerService.EventStrategies.Categories;
using NobParts.SearchService.WorkerService.EventStrategies.Manufacturers;
using NobParts.SearchService.WorkerService.EventStrategies.Pictures;
using NobParts.SearchService.WorkerService.EventStrategies.Products;
using NobParts.SearchService.WorkerService.EventStrategies.ProductTags;
using NobParts.SearchService.WorkerService.EventStrategies.SpecificationAttributeOptions;
using NobParts.SearchService.WorkerService.Services;
using NobParts.SearchService.WorkerService.Settings;
using System;

Host.CreateDefaultBuilder(args)
    .UseWindowsService() // Configures the app as a Windows Service
    .ConfigureServices((hostContext, services) =>
    {
        services.AddHostedService<Worker>();
        services.AddGrpc(options =>
        {
            options.EnableDetailedErrors = true; // For better error handling and diagnostics
        });
        services.AddHostedService<Worker>();
        services.Configure<RabbitMQSettings>(hostContext.Configuration.GetSection("RabbitMQSettings"));
        services.Configure<ElasticSearchSettings>(hostContext.Configuration.GetSection("ElasticSearchSettings"));
        services.Configure<LogSearchTermSettings>(hostContext.Configuration.GetSection("LogSearchTermSettings"));

        services.AddSingleton(sp =>
        {
            return sp.GetRequiredService<IOptions<LogSearchTermSettings>>().Value;
        });

        services.AddSingleton(sp =>
        {
            return sp.GetRequiredService<IOptions<RabbitMQSettings>>().Value;
        });
        services.AddSingleton(sp =>
        {
            return sp.GetRequiredService<IOptions<ElasticSearchSettings>>().Value;
        });
        services.AddSingleton<ProductEventStrategyResolver>();
        services.AddSingleton<ProductTagEventStrategyResolver>();
        services.AddSingleton<SpecificationAttributeOptionEventStrategyResolver>();
        services.AddSingleton<ManufacturerEventStrategyResolver>();
        services.AddSingleton<PictureEventStrategyResolver>();
        services.AddSingleton<CategoryEventStrategyResolver>();
        services.AddSingleton<ElasticSearchService>();
    })

    .ConfigureAppConfiguration((context, config) =>
    {
        var builtConfig = config.Build(); // Build temporary config to read appsettings.json

        var consulClient = new Consul.ConsulClient(c =>
        {
            c.Address = new Uri(builtConfig.GetValue<string>("ConsulSettings:Uri"));
            c.Token = builtConfig.GetValue<string>("ConsulSettings:Token");
        });

        var kvPairElastic = consulClient.KV.Get(builtConfig.GetValue<string>("ConsulSettings:ElasticSearchKey")).Result;
        if (kvPairElastic.Response != null && kvPairElastic.Response.Value != null)
        {
            var json = System.Text.Encoding.UTF8.GetString(kvPairElastic.Response.Value);
            config.AddJsonStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json)));
        }

        var kvPairRabbitMQ = consulClient.KV.Get(builtConfig.GetValue<string>("ConsulSettings:RabbitMQKey")).Result;
        if (kvPairRabbitMQ.Response != null && kvPairRabbitMQ.Response.Value != null)
        {
            var json = System.Text.Encoding.UTF8.GetString(kvPairRabbitMQ.Response.Value);
            config.AddJsonStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json)));
        }

    }).Build().Run();



