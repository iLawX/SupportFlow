using SupportFlow.Application.Common.Abstractions.Messaging;

namespace SupportFlow.Application.Features.Categories.Queries.GetCategories;

public sealed record GetCategoriesQuery : IQuery<IReadOnlyList<CategorySummaryDto>>;