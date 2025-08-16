var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("SuperTutor")
    .WithDataVolume()
    .WithPgAdmin();

builder.AddProject<Projects.SuperTutor_API>("presentation")
    .WithReference(postgres);

builder.Build().Run();