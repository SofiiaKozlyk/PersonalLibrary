namespace ClassLibrary;

public class Statistics
{
    public int Id { get; set; }
    public int Count { get; set; }
    public Statistics(int id, int count)
    {
        Id = id;
        Count = count;
    }
}
