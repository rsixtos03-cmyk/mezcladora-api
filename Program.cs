var builder = WebApplication.CreateBuilder(args);

// Servicios básicos
builder.Services.AddControllers();

// Configurar CORS para permitir celular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Usar CORS (IMPORTANTE: debe ir primero)
app.UseCors("AllowAll");

// Servir archivos estáticos (página web)
app.UseDefaultFiles();
app.UseStaticFiles();

// Mapear controladores
app.MapControllers();

// Ejecutar en todas las interfaces de red
app.Run("http://0.0.0.0:5001");
