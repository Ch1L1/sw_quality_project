using BusinessLayer.DependencyInjection;
using BusinessLayer.Mapping;
using DAL.DependencyInjection;
using ExternalServicesLayer.DependencyInjection;
using PresentationLayer.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext
builder.Services.AddStockHustlerDbContext(builder.Configuration);

// Register DAL services
builder.Services.AddRepositoriesAndUnitOfWork();

builder.Services.AddAutoMapper(typeof(MappingProfile)); // Register your Profile

builder.Services.AddExternalServices(builder.Configuration);

builder.Services.AddBusinessLayerServices();

builder.Services.AddPresentationLayer();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();


var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
app.UseSwagger();
app.UseSwaggerUI();
// }

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
