using ComService.Api.Extensions;
var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios
builder.Services.AddControllers();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// IMPORTANTE: Aquí deberías tener una extensión para configurar JWT
// builder.Services.AddJwtAuthentication(builder.Configuration); 

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ORDEN CRÍTICO PARA LA SEGURIDAD
app.UseAuthentication(); // ¿Quién eres?
app.UseAuthorization();  // ¿Tienes permiso?

app.MapControllers();
app.Run();