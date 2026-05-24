<<<<<<< Updated upstream
=======
using BussinessEntites.Interfaces;
using DBConnectivity;
using Repository;
using Service;
using Service.AutoMapper;

>>>>>>> Stashed changes
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

<<<<<<< Updated upstream
=======
#region Sql Connection Factory
builder.Services.AddSingleton<IConnectionFactory, ConnectionFactory>();
#endregion

#region Hotels Services and Repositories
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<IHotelService, HotelService>();
#endregion


#region Restaurant Services and Repositories
builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
#endregion

#region AutoMapper
AutoMapperConfiguration.InitializeMap(builder.Services);
#endregion

>>>>>>> Stashed changes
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
