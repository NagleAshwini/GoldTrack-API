using Gold.Application;
using Gold.Application.Features.Products.Commands.AddProduct;
using Gold.Application.Features.RefreshTasks;
using Gold.Infrastructure;
using Gold.Infrastructure.ServiceModel.UserManagement.Permissions;
using Gold.Persistence;
using Gold.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<GoldDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AppDb"),
     sql => sql.MigrationsAssembly("Gold.Persistence")));

builder.Services.AddApplicationServices(); // for registering mediatr
builder.Services.AddInfrastructureServices(builder.Configuration); //for registering services
builder.Services.AddPersistanceServices(); //for registering repositories
builder.Services.AddScoped<IPermissionService, PermissionService>();





// Add MediatR - scanning Application layer
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(AddProductCommandHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(RefreshTaskMetalCommandHandler).Assembly);
});




builder.Services.AddDbContext<GoldDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("AppDb"),
    sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();    // Optional: retries on transient failures
        sqlOptions.CommandTimeout(30);        // Optional: custom command timeout
    })
    .EnableSensitiveDataLogging()            // Optional: logs parameter values (useful for debugging)
);



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
