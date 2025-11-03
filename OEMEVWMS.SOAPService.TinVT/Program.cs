using OEMEVWMS.Services.TinVT;
using OEMEVWMS.SOAPService.TinVT.SoapServices;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IServiceProviders, ServiceProviders>();
builder.Services.AddSoapCore();
builder.Services.AddScoped<IPartItemTinVtSoapService, PartItemTinVtSoapService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

((IEndpointRouteBuilder)app).UseSoapEndpoint<IPartItemTinVtSoapService>("/PartItemTinVtSoapService.asmx", new SoapEncoderOptions(), SoapSerializer.DataContractSerializer);
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
