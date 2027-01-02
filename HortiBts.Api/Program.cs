using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using HortiBts.Api.Data;
using HortiBts.Api.Repositories.AddBeneficiaryGrant;
using HortiBts.Api.Repositories.ApplicationVerification.NewApplication;
using HortiBts.Api.Repositories.ApplicationVerification.OldApplication;
using HortiBts.Api.Repositories.Authentication;
using HortiBts.Api.Repositories.Bank;
using HortiBts.Api.Repositories.Benefits;
using HortiBts.Api.Repositories.Categories;
using HortiBts.Api.Repositories.Components;
using HortiBts.Api.Repositories.Crop;
using HortiBts.Api.Repositories.Dashboard.Admin;
using HortiBts.Api.Repositories.Dashboard.District;
using HortiBts.Api.Repositories.Dashboard.RHEO;
using HortiBts.Api.Repositories.Districts;
using HortiBts.Api.Repositories.EndDate;
using HortiBts.Api.Repositories.Farmers;
using HortiBts.Api.Repositories.FinancialYears;
using HortiBts.Api.Repositories.HPMIS;
using HortiBts.Api.Repositories.InvalidWords;
using HortiBts.Api.Repositories.Khasra;
using HortiBts.Api.Repositories.Machinery;
using HortiBts.Api.Repositories.MIDHComponents;
using HortiBts.Api.Repositories.MIDHSchemes;
using HortiBts.Api.Repositories.Notices;
using HortiBts.Api.Repositories.Officers;
using HortiBts.Api.Repositories.Registration.BacklogRegistration;
using HortiBts.Api.Repositories.Registration.NewRegistration;
using HortiBts.Api.Repositories.Reports.Component;
using HortiBts.Api.Repositories.Reports.CurrentFY.Applications;
using HortiBts.Api.Repositories.Reports.HPMIS;
using HortiBts.Api.Repositories.Reports.PreviousFY.Applications;
using HortiBts.Api.Repositories.Reports.PreviousFY.BacklogYearly;
using HortiBts.Api.Repositories.Reports.PreviousFY.BeneficiaryStatus;
using HortiBts.Api.Repositories.Reports.PreviousFY.Comparative;
using HortiBts.Api.Repositories.Reports.PreviousFY.Yearly;
using HortiBts.Api.Repositories.Reports.Scheme;
using HortiBts.Api.Repositories.Schemes;
using HortiBts.Api.Repositories.SubDistricts;
using HortiBts.Api.Repositories.Target;
using HortiBts.Api.Repositories.Units;
using HortiBts.Api.Repositories.Users;
using HortiBts.Api.Repositories.Villages;
using HortiBts.Api.Services.Land;
using HortiBts.Api.Services.Soil;
using HortiBts.Api.Services.Ufp;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Dapper configuration
DefaultTypeMap.MatchNamesWithUnderscores = true;

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();

builder.Services.AddMemoryCache();

// ── Database Factory
builder.Services.AddScoped<MySqlConnectionFactory, MySqlConnectionFactory>();

// ── Services
builder.Services.AddHttpClient<SoilDetailsService>();
builder.Services.AddHttpClient<UfpService>();

// Authentication and Authorization Related
builder.Services.AddScoped<AuthenticationRepository>();
builder.Services.AddScoped<LoginRepository>();
builder.Services.AddScoped<PasswordPolicyRepository>();
builder.Services.AddScoped<LoginHistoryRepository>();
builder.Services.AddScoped<RefreshTokenRepository>();
builder.Services.AddScoped<JwtTokenRepository>();
builder.Services.AddScoped<PasswordRepository>();

// Common Related
builder.Services.AddScoped<DistrictsRepository>();
builder.Services.AddScoped<SubDistrictsRepository>();
builder.Services.AddScoped<VillagesRepository>();
builder.Services.AddScoped<FinancialYearsRepository>();
builder.Services.AddScoped<OfficersRepository>();
builder.Services.AddScoped<UsersRepository>();
builder.Services.AddScoped<CategoriesRepository>();
builder.Services.AddScoped<BankRepository>();
builder.Services.AddScoped<EndDateRepository>();
builder.Services.AddScoped<MachineryRepository>();
builder.Services.AddScoped<CropRepository>();
builder.Services.AddSingleton<CaptchaService>();

// Dashboard Related
builder.Services.AddScoped<AdminDashboardRepository>();
builder.Services.AddScoped<DistrictDashboardRepository>();
builder.Services.AddScoped<RHEODashboardRepository>();

// Master Entry Related
builder.Services.AddScoped<SchemeRepository>();
builder.Services.AddScoped<SchemeDocRepository>();
builder.Services.AddScoped<FarmersDetailsByUFIDRepository>();
builder.Services.AddScoped<FarmersVerificationRepository>();
builder.Services.AddScoped<BenefitsRepository>();
builder.Services.AddScoped<NoticeRepository>();
builder.Services.AddScoped<NoticeDocRepository>();
builder.Services.AddScoped<ComponentRepository>();
builder.Services.AddScoped<UnitRepository>();
builder.Services.AddScoped<TargetRepository>();
builder.Services.AddScoped<MIDHSchemeRepository>();
builder.Services.AddScoped<MIDHSchemeDocRepository>();
builder.Services.AddScoped<MIDHComponentTypeRepository>();
builder.Services.AddScoped<MIDHComponentRepository>();
builder.Services.AddScoped<MIDHSubComponentRepository>();

// Reports Related
builder.Services.AddScoped<YearlyFarmerRegistrationRepository>();
builder.Services.AddScoped<BacklogYearlyFarmerRegistrationRepository>();
builder.Services.AddScoped<ComparativeFarmerRegistrationRepository>();
builder.Services.AddScoped<FarmerBeneficiaryStatusRepository>();
builder.Services.AddScoped<FarmerApplicationsRepository>();
builder.Services.AddScoped<NewFarmerApplicationsRepository>();
// HPMIS report
builder.Services.AddScoped<FarmersListHPMISRepository>();
builder.Services.AddScoped<FarmersDetailsHPMISRepository>();
// Scheme & Component
builder.Services.AddScoped<BacklogYearlySchemeWiseRegistrationRepository>();
builder.Services.AddScoped<BacklogYearlyComponentWiseRegistrationRepository>();

// Application Verification Related
builder.Services.AddScoped<SchemeTypeWiseNewFarmerVerificationRepository>();
builder.Services.AddScoped<SchemeWiseNewBeneficiaryApplicationRepository>();

builder.Services.AddScoped<SchemeTypeWiseOldFarmerVerificationRepository>();
builder.Services.AddScoped<SchemeWiseOldBeneficiaryApplicationRepository>();

builder.Services.AddScoped<FarmersDetailsByApplicationIdRepository>();
builder.Services.AddScoped<FarmersDetailsRepository>();
builder.Services.AddScoped<FarmerDetailsByAadhaarRepository>();
builder.Services.AddScoped<FarmerDetailsFromAgriSocietyByUFIDRepository>();
builder.Services.AddScoped<FarmerDetailsByHFIDRepository>();

builder.Services.AddScoped<ApproveRejectFarmerApplicationByDDHRepository>();
builder.Services.AddScoped<ApproveRejectFarmerApplicationByRHEORepository>();
builder.Services.AddScoped<ApprovedApplicationsWithNoAddedBenefitsRepository>();

// Registration Related
builder.Services.AddScoped<FarmerLandDetailsByHFIDRepository>();
builder.Services.AddScoped<KhasraUsageRepository>();
builder.Services.AddScoped<BacklogRegistrationRepository>();
builder.Services.AddScoped<InvalidWordsRepository>();
builder.Services.AddScoped<NewRegistrationRepository>();
builder.Services.AddScoped<LandVerificationService>();

const string CorsPolicy = "HortiClients";
List<string> origins = ["https://cghorticulture.gov.in", "https://www.cghorticulture.gov.in"];
if (builder.Environment.IsDevelopment())
    origins.AddRange(["http://localhost:5032", "http://localhost:5066"]);

builder.Services.AddCors(o => o.AddPolicy(CorsPolicy, p =>
    p.WithOrigins([.. origins]).AllowAnyHeader().AllowAnyMethod()));

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"];
if (string.IsNullOrEmpty(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Jwt:Key must be at least 32 bytes.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization(o =>
    o.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 20,
            Window = TimeSpan.FromMinutes(1)
        }));
    o.AddPolicy("lookup", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1)
        }));
});

var app = builder.Build();
app.UseExceptionHandler();

app.Use(async (ctx, next) =>
{
    ctx.Response.OnStarting(() =>
    {
        var h = ctx.Response.Headers;
        h["X-Content-Type-Options"] = "nosniff";
        h["X-Frame-Options"] = "DENY";
        h["Referrer-Policy"] = "no-referrer";
        h["Cache-Control"] = "no-store";
        return Task.CompletedTask;
    });
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();