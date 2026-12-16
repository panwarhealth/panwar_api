using System.Text.Json;
using Azure.Core.Serialization;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Panwar.Api.Data;
using Panwar.Api.Infrastructure.ClinicalStudio;
using Panwar.Api.Infrastructure.CloudflareR2;
using Panwar.Api.Infrastructure.AssistantLog;
using Panwar.Api.Infrastructure.PublicAssets;
using Panwar.Api.Services;
using Panwar.Api.Services.Ai;
using Panwar.Api.Services.Authorization;
using Panwar.Api.Services.Courses;
using Panwar.Api.Services.Edm;
using Panwar.Api.Services.Import;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Services.Timesheets;
using Panwar.Api.Services.Write;
using Panwar.Api.Shared.Middleware;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(app =>
    {
        app.UseMiddleware<CorrelationMiddleware>();
        app.UseMiddleware<AuthenticationMiddleware>();
        app.UseMiddleware<RateLimitMiddleware>();
    })
    .ConfigureLogging(logging =>
    {
        // ApplicationInsights suppresses Information by default — remove the rule so our logs get through.
        logging.Services.Configure<LoggerFilterOptions>(options =>
        {
            LoggerFilterRule? defaultRule = options.Rules.FirstOrDefault(rule =>
                rule.ProviderName == "Microsoft.Extensions.Logging.ApplicationInsights.ApplicationInsightsLoggerProvider");
            if (defaultRule is not null)
            {
                options.Rules.Remove(defaultRule);
            }
        });
    })
    .ConfigureServices((context, services) =>
    {
        // Isolated worker's default serialiser is PascalCase; camelCase is required for the React frontends.
        services.Configure<WorkerOptions>(workerOptions =>
        {
            workerOptions.Serializer = new JsonObjectSerializer(
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true
                });
        });

        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        var connectionString = context.Configuration["DATABASE_CONNECTION_STRING"]
            ?? throw new InvalidOperationException("DATABASE_CONNECTION_STRING not configured");

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(dataSource, npgsql =>
                npgsql.MigrationsHistoryTable("__ef_migrations_history", AppDbContext.SchemaName)));

        services.AddHttpClient();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IMagicLinkService, MagicLinkService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddSingleton<IEmailTemplateService, EmailTemplateService>();
        services.AddSingleton<IEntraTokenValidator, EntraTokenValidator>();
        services.AddSingleton<IGraphService, GraphService>();
        services.AddSingleton<IEmployeeRoleService, EmployeeRoleService>();

        services.AddScoped<ICloudflareR2Service, CloudflareR2Service>();

        services.AddScoped<IClientSummaryService, ClientSummaryService>();
        services.AddScoped<IEducationService, EducationService>();
        services.AddSingleton<IJobClientService, JobClientService>();
        services.AddSingleton<IJobFolderService, JobFolderService>();
        services.AddHttpClient(UrlCheckService.HttpClientName)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddScoped<IUrlCheckService, UrlCheckService>();
        services.AddScoped<ILinkService, LinkService>();
        services.AddScoped<IXmasScoreService, XmasScoreService>();
        services.AddHttpClient(CourseService.MediaDownloadClient, c => c.Timeout = TimeSpan.FromSeconds(90))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<ICourseHistoryService, CourseHistoryService>();
        services.AddScoped<ICoursePresenceService, CoursePresenceService>();
        services.AddSingleton<IClinicalStudioPublisher, ClinicalStudioPublisher>();
        services.AddScoped<ICoursePublishService, CoursePublishService>();
        services.AddScoped<ICourseAssistantService, CourseAssistantService>();
        services.AddSingleton<ICourseAssistantJobs, CourseAssistantJobs>();
        services.AddSingleton<IAssistantTurnLog, FileAssistantTurnLog>();

        services.AddSingleton<IEdmMailSender, AcsEdmMailSender>();
        services.AddSingleton<IPublicAssetStore, PublicAssetStore>();
        services.AddScoped<IEdmSubscriptionService, EdmSubscriptionService>();
        services.AddScoped<IEdmListService, EdmListService>();
        services.AddScoped<EdmCampaignQueries>();
        services.AddScoped<IEdmCampaignService, EdmCampaignService>();
        services.AddScoped<IEdmSendService, EdmSendService>();
        services.AddScoped<IEdmReportService, EdmReportService>();
        services.AddScoped<IEdmTrackingService, EdmTrackingService>();
        services.AddScoped<IEdmSendEngine, EdmSendEngine>();
        services.AddHttpClient(EdmSyncService.HttpClientName, c => c.Timeout = TimeSpan.FromSeconds(60));
        services.AddScoped<IEdmSyncService, EdmSyncService>();

        services.AddScoped<ITsPersonDirectory, TsPersonDirectory>();
        services.AddScoped<ITsViewerService, TsViewerService>();
        services.AddScoped<ITsAccessService, TsAccessService>();
        services.AddScoped<ITsBudgetAlertService, TsBudgetAlertService>();
        services.AddScoped<ITsTimeService, TsTimeService>();
        services.AddScoped<ITsJobService, TsJobService>();
        services.AddScoped<ITsClientService, TsClientService>();
        services.AddScoped<ITsTaskService, TsTaskService>();
        services.AddScoped<ITsHolidayService, TsHolidayService>();
        services.AddScoped<ITsPeopleService, TsPeopleService>();
        services.AddScoped<ITsTeamService, TsTeamService>();
        services.AddScoped<ITsScheduleService, TsScheduleService>();
        services.AddScoped<ITsScheduleExportService, TsScheduleExportService>();
        services.AddScoped<ITsCalendarFeedService, TsCalendarFeedService>();
        services.AddScoped<ITsActivityService, TsActivityService>();
        services.AddScoped<ITsReportService, TsReportService>();
        services.AddSingleton<ITsReportExporter, TsReportExporter>();
        services.AddScoped<ITsSavedReportService, TsSavedReportService>();
        services.AddScoped<ITsReportScheduleService, TsReportScheduleService>();
        services.AddScoped<ITsReportScheduleSender, TsReportScheduleSender>();
        services.AddHttpClient(TsImportService.HttpClientName, c => c.Timeout = TimeSpan.FromMinutes(2));
        services.AddScoped<ITsImportService, TsImportService>();

        services.AddScoped<IJbViewerService, JbViewerService>();
        services.AddScoped<IJbPeopleService, JbPeopleService>();
        services.AddScoped<IJbBoardService, JbBoardService>();
        services.AddScoped<IJbChanges, JbChanges>();
        services.AddScoped<IJbCardFinder, JbCardFinder>();
        services.AddScoped<IJbCardService, JbCardService>();
        services.AddScoped<IJbStepService, JbStepService>();
        services.AddScoped<IJbCommentService, JbCommentService>();
        services.AddScoped<IJbTagService, JbTagService>();
        services.AddScoped<IJbCardSettingsService, JbCardSettingsService>();
        services.AddScoped<IJbTemplateService, JbTemplateService>();
        services.AddScoped<IJbListService, JbListService>();
        services.AddScoped<IJbActivityQueryService, JbActivityQueryService>();
        services.AddScoped<IJbBellService, JbBellService>();
        services.AddScoped<IJbReminderService, JbReminderService>();
        services.AddScoped<IJbEmailService, JbEmailService>();
        services.AddScoped<IJbMeService, JbMeService>();
        services.AddScoped<IJbCalendarService, JbCalendarService>();
        services.AddScoped<IJbExportService, JbExportService>();
        services.AddScoped<IJbSharePointService, JbSharePointService>();

        services.AddScoped<IPlacementWriteService, PlacementWriteService>();
        services.AddScoped<IEducationWriteService, EducationWriteService>();
        services.AddSingleton<IImportProgress, ImportProgress>();
        services.AddScoped<IAnthropicService, AnthropicService>();
        services.AddScoped<IImportReconciliationService, ImportReconciliationService>();
        services.AddScoped<IImportService, ImportService>();

        // Multiple IDashboardAccessPolicy registrations are composed by the resolver.
        services.AddScoped<IDashboardAccessPolicy, EmployeeAccessPolicy>();
        services.AddScoped<IDashboardAccessPolicy, ClientMembershipAccessPolicy>();
        services.AddScoped<IDashboardAccessResolver, DashboardAccessResolver>();
    })
    .Build();

host.Run();
