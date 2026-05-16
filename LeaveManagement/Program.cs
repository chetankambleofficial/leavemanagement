using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Services;

using LeaveManagement.data.Interfaces;
using LeaveManagement.data.Repositories;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

using LeaveManagement.Utilities.Helper;
using LeaveManagement.Core.Interfaces;
using LeaveManagement.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews().
AddJsonOptions(options =>
                options.JsonSerializerOptions.PropertyNamingPolicy=null);

builder.Services.AddScoped<DbHelper>();

builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IDesignationRepository, DesignationRepository>();
builder.Services.AddScoped<IDesignationService, DesignationService>();
//builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
//builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmpManagementRepository, EmpManagementRepository>();
builder.Services.AddScoped<IEmpManagementService, EmpManagementService>();
builder.Services.AddScoped<IApplyLeaveRepository, ApplyLeaveRepository>();
builder.Services.AddScoped<IApplyLeaveService, ApplyLeaveService>();
builder.Services.AddScoped<IApproveLeaveService, ApproveLeaveService>();
builder.Services.AddScoped<IApproveLeaveRepository, ApproveLeaveRepository>();
builder.Services.AddScoped<ILeaveStatusRepository, LeaveStatusRepository>();
builder.Services.AddScoped<ILeaveStatusService, LeaveStatusService>();
builder.Services.AddScoped<
    ILeaveBalanceRepository,
    LeaveBalanceRepository>();

builder.Services.AddScoped<
    ILeaveBalanceService,
    LeaveBalanceService>();


builder.Services.AddSession();
var jwtSettings = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters

    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured")))

    };

});
builder.Services.AddAuthorization();
//logger1
//Log.Logger = new LoggerConfiguration()

//    .ReadFrom.Configuration(builder.Configuration)

//    .Enrich.FromLogContext()

//    .CreateLogger();


var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles(); 

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();