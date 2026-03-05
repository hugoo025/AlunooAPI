using AlunooAPI.Interfaces;
using AlunooAPI.Repositories;
using AlunooAPI.Services;
using AlunooAPI.Interfaces.IRepositories;
using AlunooAPI.Repositories;
using AlunooAPI.Services;
using Microsoft.EntityFrameworkCore;
using AlunooAPI.Data;

var builder = WebApplication.CreateBuilder(args);

string mySqlConnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DataContext>(options => options.UseMySql(mySqlConnection, ServerVersion.AutoDetect(mySqlConnection)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();
builder.Services.AddScoped<ICursoRepository, CursoRepository>();
builder.Services.AddScoped<AlunoService>();
builder.Services.AddScoped<CursoService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();