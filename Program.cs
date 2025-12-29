using ChecklistWebApi.Data;
using ChecklistWebApi.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ChecklistDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LDOConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddScoped<ChecklistService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
    );
});
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAngularDev",
//        policy => policy
//           .WithOrigins("http://localhost:4200", "https://woq-apps.woqoddev.dev")
//            .AllowAnyMethod()
//            .AllowAnyHeader()
//            .AllowCredentials());
//});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Checklist API V1"));
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/checklist-api/swagger/v1/swagger.json", "Checklist API V1"));
}

//app.UseHttpsRedirection();
app.UseRouting();
//app.UseCors("AllowAngularDev");
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
