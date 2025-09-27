using Catalog.API.Data.Context;
using Catalog.API.Data.entities;
using Catalog.API.Records;
using GreenDonut.Data;
using HotChocolate.Types.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Types;

    [QueryType]
    public static class Query
    {
    public static string SayHello(string name = "world") => $"hello {name}";

    public static NoteBook GetNoteBook() => new NoteBook("C#book", new Author("john"));
    }

[QueryType]

public static class productsQueries
{
    
    public static async Task<Product?> GetProductsByNameAsync(
                    string name,
                   
                    ProductContext productContext,
                    CancellationToken cancellationToken) =>
        await productContext.products
        .FirstOrDefaultAsync(prod => prod.Name == name, cancellationToken);

    [UsePaging]
    [UseFiltering]
    public static async Task<Connection<Product>> GetProductsAsync(
                   PagingArguments pagingArgs,
                   QueryContext<Product> queryContext,
                   ProductContext productContext,
                   CancellationToken cancellationToken) =>
       await productContext.products
       .OrderBy(prod => prod.Name)
        .With(queryContext)
        .ToPageAsync(pagingArgs, cancellationToken)
        .ToConnectionAsync();
}

