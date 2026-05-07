namespace Domain.Models;

public class Books
{
    public int BookId { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int PublicationYear { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalCopies { get; set; }
}
