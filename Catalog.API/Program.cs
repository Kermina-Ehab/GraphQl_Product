using Catalog.API.Data.Context;
using Catalog.API.Data.entities;
using Catalog.API.Types;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddGraphQL() 
    .AddTypes()
    .AddMutationConventions()   // for union return type
    .AddInMemorySubscriptions()  // registers pub/sub in memory
    .AddProjections()
    .AddPagingArguments()
    .AddFiltering()
    .AddSorting();
builder.Services.AddDbContext<ProductContext>(opt => opt.UseSqlite("DataSource=app.db"));
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var contextService=scope.ServiceProvider.GetRequiredService<ProductContext>();
    await contextService.Database.EnsureCreatedAsync(); 

    if (!await contextService.products.AnyAsync())
    {
        contextService.products.AddRange(new Product ("mobile",  30 ),
                                         new Product ("Tv",  10 ),
                                         new Product ("watch" , 40));

       await  contextService.SaveChangesAsync();
    }
}

    app.MapGraphQL();

app.RunWithGraphQLCommands(args);
