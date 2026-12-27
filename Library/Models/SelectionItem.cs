namespace Library.Models;

public class SelectionItem<T>
{
    public string Name { get; set; }
    public T Value { get; set; }
}
