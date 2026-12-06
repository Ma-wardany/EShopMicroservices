var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Shopping_web>("shopping-web");

builder.Build().Run();
