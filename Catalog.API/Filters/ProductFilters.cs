using Catalog.API.Data.entities;
using HotChocolate.Data.Filters;

namespace Catalog.API.Filters
{
    public class ProductFilters:FilterInputType<Product>
    {
        protected override void Configure(IFilterInputTypeDescriptor<Product> descriptor)
        {
            descriptor.BindFieldsExplicitly();
            descriptor.Field(x => x.Count); // force graphql user to use certain filters which you define
        }
    }
}
