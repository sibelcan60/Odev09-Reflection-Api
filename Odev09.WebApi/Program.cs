using Odev09.WebApi.Filters;
using Odev09.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Filter'larý ekliyoruz
builder.Services.AddControllers(opt =>
{
    opt.Filters.Add<TimingActionFilter>();
    opt.Filters.Add<GlobalExceptionFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Bizim yazdýðýmýz Middleware'i ekliyoruz
app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();