using AsistenciaAPI.Interfaces;
using AsistenciaAPI.Persistencia;
using AsistenciaAPI.Aplicacion.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Repositorio en memoria para que no se pierdan los datos al reiniciar la app
builder.Services.AddSingleton<IAsistenciaRepository, AsistenciaRepositoryInMemory>();
builder.Services.AddScoped<IAsistenciaService, AsistenciaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
