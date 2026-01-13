var builder = WebApplication.CreateBuilder(args);



//contorllers anger att det är ett webbapi

builder.Services.AddControllers();


var app = builder.Build();


//routing måste alltid sättas upp och specas i detalj i kontrollern
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});







app.Run();
