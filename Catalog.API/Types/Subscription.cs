using Catalog.API.Data.Context;
using Catalog.API.Data.entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Types
{
    [SubscriptionType]
    public static class Subscription
    {
        [Subscribe]
        [Topic]
        public async static Task<Product> onProductCreated(
            [EventMessage] int productid,
             ProductContext productContext,
             CancellationToken cancellationToken)
        {
            return await  productContext.products.FirstAsync(t => t.Id == productid, cancellationToken);
        }  
    }
}
