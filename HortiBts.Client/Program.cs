using ApexCharts;
using HortiBts.Client;
using HortiBts.Client.MultiLanguage;
using HortiBts.Client.Services.AddBeneficiaryGrant;
using HortiBts.Client.Services.ApplicationVerification.NewApplication;
using HortiBts.Client.Services.ApplicationVerification.OldApplication;
using HortiBts.Client.Services.Authentication;
using HortiBts.Client.Services.Bank;
using HortiBts.Client.Services.Benefits;
using HortiBts.Client.Services.Captcha;
using HortiBts.Client.Services.Categories;
using HortiBts.Client.Services.Common;
using HortiBts.Client.Services.Components;
using HortiBts.Client.Services.Crop;
using HortiBts.Client.Services.Dashboard.Admin;
using HortiBts.Client.Services.Dashboard.District;
using HortiBts.Client.Services.Dashboard.RHEO;
using HortiBts.Client.Services.Districts;
using HortiBts.Client.Services.EndDate;
using HortiBts.Client.Services.Farmers;
using HortiBts.Client.Services.FinancialYears;
using HortiBts.Client.Services.HPMIS;
using HortiBts.Client.Services.InvalidWords;
using HortiBts.Client.Services.Khasra;
using HortiBts.Client.Services.Machinery;
using HortiBts.Client.Services.MIDHComponents;
using HortiBts.Client.Services.MIDHSchemes;
using HortiBts.Client.Services.NewRegistration;
using HortiBts.Client.Services.Notices;
using HortiBts.Client.Services.Officers;
using HortiBts.Client.Services.Registration.BacklogRegistration;
using HortiBts.Client.Services.Reports;
using HortiBts.Client.Services.Reports.Component;
using HortiBts.Client.Services.Reports.CurrentFY.Applications;
using HortiBts.Client.Services.Reports.HPMIS;
using HortiBts.Client.Services.Reports.PreviousFY.Applications;
using HortiBts.Client.Services.Reports.PreviousFY.BacklogYearly;
using HortiBts.Client.Services.Reports.PreviousFY.Comparative;
using HortiBts.Client.Services.Reports.PreviousFY.Yearly;
using HortiBts.Client.Services.Reports.Scheme;
using HortiBts.Client.Services.Schemes;
using HortiBts.Client.Services.Soil;
using HortiBts.Client.Services.SubDistricts;
using HortiBts.Client.Services.Target;
using HortiBts.Client.Services.Ufp;
using HortiBts.Client.Services.Units;
using HortiBts.Client.Services.Users;
using HortiBts.Client.Services.Villages;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.ClearAfterNavigation = true;

});


builder.Services.AddApexCharts(e =>
{
    e.GlobalOptions = new ApexChartBaseOptions
    {
        Chart = new ApexCharts.Chart
        {
            Background = "transparent",                 // card background shows through in both themes
            Toolbar = new ApexCharts.Toolbar { Show = false },
            FontFamily = "Geist, Noto Sans Devanagari"
        }
    };
});

// ── Authentication

builder.Services.AddScoped<TokenAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<TokenAuthenticationStateProvider>());
builder.Services.AddAuthorizationCore();
builder.Services.AddTransient<AuthorizationMessageHandler>();
builder.Services.AddTransient<RefreshTokenDelegatingHandler>();
builder.Services.AddScoped<AuthenticationApiService>();
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<LocalStorageService>();

// HttpClient pointed at the Api project (not the WASM host itself)
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5170");
    client.Timeout = TimeSpan.FromMinutes(10);
})
.AddHttpMessageHandler<RefreshTokenDelegatingHandler>()
.AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));

builder.Services.AddHttpClient("Api.Refresh", client =>
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5170"));

builder.Services.AddSingleton<LanguageService>();

// ── Feature Services (Master Data) — API-backed implementations
builder.Services.AddScoped<SoilDetailsApiService>();

// Common Related
builder.Services.AddScoped<CaptchaApiService>();
builder.Services.AddScoped<DistrictsApiService>();
builder.Services.AddScoped<SubDistrictsApiService>();
builder.Services.AddScoped<VillagesApiService>();
builder.Services.AddScoped<FinancialYearsApiService>();
builder.Services.AddScoped<OfficersApiService>();
builder.Services.AddScoped<ExcelExportService>();
builder.Services.AddScoped<UsersApiService>();
builder.Services.AddScoped<CategoriesApiService>();
builder.Services.AddScoped<BankApiService>();
builder.Services.AddScoped<EndDateApiService>();
builder.Services.AddScoped<MachineryApiService>();
builder.Services.AddScoped<CropApiService>();

// Dashboard Related
builder.Services.AddScoped<AdminDashboardApiService>();
builder.Services.AddScoped<DistrictDashboardApiService>();
builder.Services.AddScoped<RHEODashboardApiService>();

// Master Entry Related
builder.Services.AddScoped<NoticesApiService>();
builder.Services.AddScoped<SchemesApiService>();

builder.Services.AddScoped<FarmersDetailsByUFIDApiService>();
builder.Services.AddScoped<FarmersVerificationForUFPApiService>();
builder.Services.AddScoped<BenefitsApiService>();
builder.Services.AddScoped<MidhSchemesApiService>();
builder.Services.AddScoped<ComponentsApiService>();
builder.Services.AddScoped<UnitsApiService>();
builder.Services.AddScoped<TargetApiService>();
builder.Services.AddScoped<MIDHComponentTypeApiService>();
builder.Services.AddScoped<MIDHComponentApiService>();
builder.Services.AddScoped<MIDHSubComponentApiService>();

// Reports Related
builder.Services.AddScoped<YearlyFarmerRegistrationApiService>();
builder.Services.AddScoped<BacklogYearlyFarmerRegistrationApiService>();
builder.Services.AddScoped<ComparativeFarmerRegistrationApiService>();
builder.Services.AddScoped<FarmerBeneficiaryStatusApiService>();
builder.Services.AddScoped<FarmerApplicationsListApiService>();
builder.Services.AddScoped<NewFarmerApplicationsListApiService>();

// HPMIS
builder.Services.AddScoped<FarmersListHPMISApiService>();
builder.Services.AddScoped<FarmersDetailsHPMISApiService>();

// Scheme & Component
builder.Services.AddScoped<BacklogYearlySchemeWiseRegistrationApiService>();
builder.Services.AddScoped<BacklogYearlyComponentWiseRegistrationApiService>();

// Application Verification Related
builder.Services.AddScoped<SchemeTypeWiseNewApplicationVerificationApiService>();
builder.Services.AddScoped<SchemeWiseNewBeneficiaryApplicationApiService>();

builder.Services.AddScoped<SchemeTypeWiseOldApplicationVerificationApiService>();
builder.Services.AddScoped<SchemeWiseOldBeneficiaryApplicationApiService>();

builder.Services.AddScoped<FarmersDetailsByApplicationIdApiService>();
builder.Services.AddScoped<FarmersDetailsApiService>();
builder.Services.AddScoped<FarmerDetailsByAadhaarApiService>();
builder.Services.AddScoped<FarmerDetailsFromAgriSocietyByUFIDApiService>();
builder.Services.AddScoped<FarmerDetailsByHFIDApiService>();

builder.Services.AddScoped<ApproveRejectFarmerApplicationByDDHApiService>();
builder.Services.AddScoped<ApproveRejectFarmerApplicationByRHEOApiService>();
builder.Services.AddScoped<ApprovedApplicationsWithNoAddedBenefitsApiService>();

//Registration Related
builder.Services.AddScoped<BacklogRegistrationApiService>();
builder.Services.AddScoped<FarmerLandDetailsByHfidApiService>();
builder.Services.AddScoped<KhasraUsageApiService>();
builder.Services.AddScoped<UfpApiService>();
builder.Services.AddScoped<InvalidWordsApiService>();


builder.Services.AddScoped<NewRegistrationApiService>();

builder.Logging.AddFilter("Microsoft.AspNetCore.Authorization.DefaultAuthorizationService", LogLevel.Warning);

await builder.Build().RunAsync();


