// Mensaje.cs
#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal.Models;

[Table("Mensaje")]
public partial class Mensaje
{
    [Key]
    public int IdMensaje { get; set; }

    public int FkActividad { get; set; }

    public int FkUsuario { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaMensaje { get; set; }

    [Required]
    [StringLength(200)]
    [Column("Mensaje")]
    public string Mensaje1 { get; set; }

    [ForeignKey("FkActividad")]
    [InverseProperty("Mensajes")]
    public virtual Actividad FkActividadNavigation { get; set; }

    [ForeignKey("FkUsuario")]
    [InverseProperty("Mensajes")]
    public virtual Usuario FkUsuarioNavigation { get; set; }
}