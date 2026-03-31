using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExoEntity.Entities;

[Table("livres")]
internal class Livre
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("titre")]
    [MaxLength(100)]
    public string Titre { get; set; } = null!;
}
