namespace ListBoxMVVM.Models;

public class BoardGameModel
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }
    public double Rating { get; set; }
}