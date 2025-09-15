using Microsoft.Extensions.FileProviders;
using StartupMarketApp;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddSwaggerGen();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDomainServicesAndRepositories(builder.Configuration);
//builder.Services.AddHangfireService(builder.Configuration);
builder.Services.AddDbContext(builder.Configuration);
builder.Services.AddCorsHandle();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None); 
     
    });
}


app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
{
	FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "uploads")),
	RequestPath = "/uploads"
});


app.UseCors();

app.UseAuthentication();

app.UseAuthorization();


app.UseHttpsRedirection();


app.MapControllers();

app.Run();
