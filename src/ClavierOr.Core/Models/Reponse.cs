namespace ClavierOr.Core.Models;

public class Reponse
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public Question? Question { get; set; }

    public string Texte { get; set; } = string.Empty;
    public bool EstCorrect { get; set; }
    public string? Explication { get; set; }

    public Reponse()
    {
    }

    public Reponse(string texte, bool estCorrect, string? explication = null)
    {
        Texte = texte;
        EstCorrect = estCorrect;
        Explication = explication;
    }
}