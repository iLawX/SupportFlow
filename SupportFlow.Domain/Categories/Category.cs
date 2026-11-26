namespace SupportFlow.Domain.Categories;

public sealed class Category
{
    public byte Id { get; private set; }
    public string Name { get; private set; } = null!;

    private Category() { }
}