using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; // <-- Asegúrate de incluir este using

namespace PruebaCondominios.Models
{
    public abstract class EntidadAuditable
    {
        // ==============================
        // INFORMACIÓN DE CREACIÓN
        // ==============================

        [Required]
        [ValidateNever] // <-- AGREGAR ESTA LÍNEA
        public DateTime? FechaCreacion { get; set; }

        public int? IdUsuarioCreacion { get; set; }

        [StringLength(150)]
        public string? NombreUsuarioCreacion { get; set; }

        // ==============================
        // INFORMACIÓN DE MODIFICACIÓN
        // ==============================

        public DateTime? FechaModificacion { get; set; }

        public int? IdUsuarioModificacion { get; set; }

        [StringLength(150)]
        public string? NombreUsuarioModificacion { get; set; }

        // ==============================
        // INFORMACIÓN DE ELIMINACIÓN
        // ==============================

        public DateTime? FechaEliminacion { get; set; }

        public int? IdUsuarioEliminacion { get; set; }

        [StringLength(150)]
        public string? NombreUsuarioEliminacion { get; set; }

        // ==============================
        // MENSAJE DE AUDITORÍA
        // ==============================

        [StringLength(500)]
        public string? MensajeAuditoria { get; set; }
    }
}