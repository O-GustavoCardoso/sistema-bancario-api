using CrudBancoApi.Models.Middleware;
using CrudBancoApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<Banco>();
builder.Services.AddSingleton<ContaService>();
builder.Services.AddSingleton<ClienteService>();
builder.Services.AddSingleton<InvestimentoService>();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();