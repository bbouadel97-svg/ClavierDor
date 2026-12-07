using ClavierOr.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ClavierOr.Infrastructure;

public class ClavierOrContext : DbContext
{
    public ClavierOrContext(DbContextOptions<ClavierOrContext> options)
        : base(options)
    {
    }

    public DbSet<Joueur> Joueurs => Set<Joueur>();
    public DbSet<Partie> Parties => Set<Partie>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Reponse> Reponses => Set<Reponse>();
    public DbSet<Score> Scores => Set<Score>();
    public DbSet<Joker> Jokers => Set<Joker>();
    public DbSet<Historique> Historiques => Set<Historique>();
    public DbSet<Role> Roles => Set<Role>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 1,
                Nom = "Front-End",
                Description = "Spécialiste interface",
                BonusPoints = 3,
                MultiplicateurScore = 1.0,
                AvantageSpecial = "Peut changer de question + bonus de fluidité UI"
            },
            new Role
            {
                Id = 2,
                Nom = "Back-End",
                Description = "Spécialiste logique serveur",
                BonusPoints = 5,
                MultiplicateurScore = 1.0,
                AvantageSpecial = "Rattrapage automatique une fois + robustesse"
            },
            new Role
            {
                Id = 3,
                Nom = "Mobile",
                Description = "Spécialiste mobile",
                BonusPoints = 2,
                MultiplicateurScore = 1.05,
                AvantageSpecial = "Accès aux indices + multiplicateur léger"
            }
        );
    }
}