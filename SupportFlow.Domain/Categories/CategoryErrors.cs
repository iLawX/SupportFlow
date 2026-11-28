using SupportFlow.Domain.Common.Results;

namespace SupportFlow.Domain.Categories;

public static class CategoryErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Category.NotFound",
        "The specified category was not found.");
}