using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExoEntity.Entities;

[Table("Emprunts")]
internal class Emprunt
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("dateEmprunt")]
    public DateTime DateEmprunt { get; set; } = DateTime.Now;

    [Required]
    [Column("idLivre")]
    public int IdLivre { get; set; }

    [ForeignKey(nameof(IdLivre))]
    public Livre Livre { get; set; } = null!;

    [Required]
    [Column("idBibliotheque")]
    public int IdBibliotheque { get; set; }

    [ForeignKey(nameof(IdBibliotheque))]
    public Bibliotheque Bibliotheque { get; set; } = null!;
}
