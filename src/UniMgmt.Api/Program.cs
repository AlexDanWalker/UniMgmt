using Microsoft.EntityFrameworkCore;
using UniMgmt.Infrastructure.Data;
using UniMgmt.Infrastructure.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Database connection
var connectionString = builder.Configuration.GetConnectionString("MySqlConnection");
builder.Services.AddDbContext<UniMgmtDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Build the app
var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<UniMgmtDbContext>();
    try
    {
        Console.WriteLine(" Applying migrations...");
        dbContext.Database.Migrate();

        Console.WriteLine(" Seeding initial data...");
        DatabaseSeeder.Seed(dbContext);

        Console.WriteLine(" Database ready!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" Database initialization failed: {ex.Message}");
        throw;
    }
}

// Middleware pipeline
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();