namespace ClassLibrary.Entities;

public class AddBook
{
    public int id_book { get; set; }
    public int id_user { get; set; }
    public string Status { get; set; }
    public AddBook()
    {

    }
    public AddBook(int id_book, int id_user, string status)
    {
        this.id_book = id_book;
        this.id_user = id_user;
        Status = status;
    }
}
