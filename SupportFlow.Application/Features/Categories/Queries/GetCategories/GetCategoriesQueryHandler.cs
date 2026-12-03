using Microsoft.EntityFrameworkCore;
using SupportFlow.Application.Common.Abstractions.Data;
using SupportFlow.Application.Common.Abstractions.Messaging;
using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Application.Features.Categories.Queries.GetCategories;

public sealed class GetCategoriesQueryHandler(IApplicationDbContext context) : IQueryHandler<GetCategoriesQuery, IReadOnlyList<CategorySummaryDto>>
{
    public async Task<Result<IReadOnlyList<CategorySummaryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await context.Categories
            .OrderBy(c => c.Id)
            .Select(c => new CategorySummaryDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);

        return categories;
    }
}