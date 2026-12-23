using OEL_PMUD.GrpcService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();
app.MapGrpcService<ExamRemoteService>();
app.MapGet("/", () => "OEL_PMUD gRPC Service is running on https://localhost:7027. Use a gRPC client to call ExamRemote.");

app.Run();
