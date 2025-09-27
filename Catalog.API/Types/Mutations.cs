using Catalog.API.Data.Context;
using Catalog.API.Data.entities;
using Catalog.API.ErrorTypes;
using HotChocolate.Subscriptions;

namespace Catalog.API.Types
{
    [MutationType]
    public  class Productmutations
    {
        public  async Task<FieldResult<Product, ProductErrorInsertion>> AddProduct(
            string productName,
            int productCount,
            [Service] ProductContext productContext,
            CancellationToken cancellationToken,
           [Service] ITopicEventSender topicEvent) 
        {
            if (productName is null )
                return new ProductErrorInsertion();

            var newproduct = new Product(productName, productCount);
            await productContext.products.AddAsync(newproduct);
            await productContext.SaveChangesAsync();
            await topicEvent.SendAsync(nameof(Subscription.onProductCreated), newproduct.Id, cancellationToken);
            return newproduct;
        }
    }
}
