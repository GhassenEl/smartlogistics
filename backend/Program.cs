using SmartLogistics.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton(LogisticsStore.Seed());
builder.Services.AddSingleton<LogisticsService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins(
                "http://localhost:3015",
                "http://127.0.0.1:3015",
                "http://localhost:3000"
            )
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("frontend");
app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    app = "SmartLogistics",
    stack = ".NET 8 + Next.js",
    time = DateTime.UtcNow
}));

app.Run("http://0.0.0.0:5015");
