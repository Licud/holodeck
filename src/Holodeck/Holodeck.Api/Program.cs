using Holodeck.Api.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHolodeckApi(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
