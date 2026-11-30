using Notes.Api.ExceptionHandling;
using Notes.Application;
using Notes.Infrastructure;
using Notes.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var traceId = System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

        context.ProblemDetails.Extensions.TryAdd("traceId", traceId);
    };
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);


var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    Console.WriteLine("Текущая среда: Development");
//}

//var dbOptions = app.Services.GetRequiredService<IOptions<DatabaseOptions>>().Value;
//app.Logger.LogInformation("AutoMigrate: {AutoMigrate}", dbOptions.AutoMigrate);

await app.Services.InitializeInfrastructureAsync(app.Lifetime.ApplicationStopping);

app.UseExceptionHandler();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();