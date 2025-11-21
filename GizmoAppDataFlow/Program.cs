using System.Reflection;
using Gizmo.DAL.Contexts;
using GizmoAppDataFlow.Factories;
using GizmoAppDataFlow.Interfaces;
using GizmoAppDataFlow.Options;
using GizmoAppDataFlow.Service;
using Microsoft.EntityFrameworkCore;
using Unchase.Swashbuckle.AspNetCore.Extensions.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DefaultDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("ClientConnection")));
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

builder.Services.Configure<DefaultOptions>(builder.Configuration);

builder.Services.AddTransient<DbService>();
builder.Services.AddTransient<ExportService>();
builder.Services.AddTransient<ImportService>();
builder.Services.AddTransient<IDbContextFactory, DbContextFactory>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
    options.IncludeXmlCommentsFromInheritDocs(includeRemarks: true, excludedTypes: typeof(string));
    options.AddEnumsWithValuesFixFilters();
});

builder.Services.AddCors(options =>
{
    var allowedHosts = builder.Configuration.GetSection("Policy:AllowOrigins:AllowedHosts").Get<string[]>();

    if (allowedHosts?.Length > 0)
    {
        options.AddPolicy("AllowSpecificOrigin",
            policyBuilder => policyBuilder.WithOrigins()
                .WithMethods("GET", "POST")
                .AllowCredentials());
    }
    
    options.AddPolicy("AllowAllOrigin",
        policyBuilder => policyBuilder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseCors(builder.Configuration["Policy:AllowOrigins:OriginsSet"]!);

app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();