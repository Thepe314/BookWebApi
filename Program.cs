
using BookWebApi.Data;
using BookWebApi.Repository;
using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

// Load .env
Env.Load();

string dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD")
    ?? throw new Exception("DB_PASSWORD not found in .env");

// Inject real password into connection string
string connectionString = builder.Configuration.GetConnectionString("BookUserConnection")!
    .Replace("Password=PLACEHOLDER", $"Password={dbPassword}");

builder.Configuration["ConnectionStrings:BookUserConnection"] = connectionString;

builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IBookRepository, BookRepository>();



var app = builder.Build();

app.UseHttpsRedirection();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();



app.Run();


