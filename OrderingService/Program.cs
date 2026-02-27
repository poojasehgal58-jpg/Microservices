using Microsoft.EntityFrameworkCore;
using OrderingService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<OrderingDbContext>(opt => opt.UseSqlServer(@"Server=POOJA\SQLEXPRESS;Database=OrgEFDb_Microservice2;
            Trusted_Connection=True;Encrypt=False"));

var app = builder.Build();
app.MapControllers();
app.Run();
