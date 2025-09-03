using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using RealEstateMillion.API.Configuration;
using RealEstateMillion.Application.Services;
using RealEstateMillion.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
BsonDefaults.GuidRepresentation = GuidRepresentation.Standard;


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDb"));

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;

    if (string.IsNullOrWhiteSpace(settings.Connection))
        throw new ArgumentNullException("MongoDbSettings.Connection");

    if (string.IsNullOrWhiteSpace(settings.Database))
        throw new ArgumentNullException("MongoDbSettings.Database");

    var mongoClientSettings = MongoClientSettings.FromConnectionString(settings.Connection);
    var client = new MongoClient(mongoClientSettings);

    return client.GetDatabase(settings.Database);
});
builder.Services.AddScoped(typeof(IRepository<>), typeof(MongoRepository<>));
builder.Services.AddScoped<IPropertyService, PropertyService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseCors("AllowFrontend");
app.Run();
