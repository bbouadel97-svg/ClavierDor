using System.Collections.Generic;
using System.Linq;

namespace ClavierOr.Core.Models;

public class Question
{
    public int Id { get; set; }
    public string Enonce { get; set; } = string.Empty;
    public DifficulteQuestion Difficulte { get; set; }
    public CategorieQuestion Categorie { get; set; }
    public int PointsAttribues { get; set; }
    public int TempsLimite { get; set; }
    public TypeQuestion Type { get; set; }
    public List<Reponse> Reponses { get; set; } = new();

    public Question()
    {
    }

    public Question(
        string enonce,
        DifficulteQuestion difficulte,
        CategorieQuestion categorie,
        TypeQuestion type = TypeQuestion.QCM)
    {
        Enonce = enonce;
        Difficulte = difficulte;
        Categorie = categorie;
        Type = type;
        PointsAttribues = CalculerPointsSelonDifficulte(difficulte);
        TempsLimite = CalculerTempsSelonDifficulte(difficulte);
    }

    private static int CalculerPointsSelonDifficulte(DifficulteQuestion difficulte) =>
        difficulte switch
        {
            DifficulteQuestion.Facile => 10,
            DifficulteQuestion.Moyen => 25,
            DifficulteQuestion.Difficile => 50,
            DifficulteQuestion.Boss => 100,
            _ => 10
        };

    private static int CalculerTempsSelonDifficulte(DifficulteQuestion difficulte) =>
        difficulte switch
        {
            DifficulteQuestion.Facile => 30,
            DifficulteQuestion.Moyen => 60,
            DifficulteQuestion.Difficile => 90,
            DifficulteQuestion.Boss => 120,
            _ => 30
        };

    public IEnumerable<Reponse> ObtenirBonnesReponses() =>
        Reponses.Where(reponse => reponse.EstCorrect);

    public bool VerifierReponse(int reponseId) =>
        Reponses.FirstOrDefault(reponse => reponse.Id == reponseId)?.EstCorrect ?? false;
}

public enum DifficulteQuestion
{
    Facile,
    Moyen,
    Difficile,
    Boss
}

public enum CategorieQuestion
{
    Anglais,
    LogiqueRaisonnement,
    AlgorithmiqueProgrammation,
    CultureGenerale,
    MetiersInformatique
}

public enum TypeQuestion
{
    QCM,
    VraiFaux,
    TexteLibre,
    Code
}