using Dto_Common_Enteties;
using IBll_Services;
using IDal_Reposirory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddPolicy("Allow All", opt => opt.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
builder.Services.AddScoped<IcarsBll, Bll_Services.CarsBll>();
builder.Services.AddScoped<IDal_Repository_Cars, Dal_Repository.Cars>();
builder.Services.AddScoped<IBll_Services.IBll<CarModelDto>, Bll_Services.CarModelsBll>();
// Configure the HTTP request pipeline.
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Allow All");

app.UseAuthorization();

app.MapControllers();

app.Run();
