using DientesLimpios.Core.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Infraestructura.Persistencia.Configuraciones
{
    public class DentistaConfig : IEntityTypeConfiguration<Dentista>
    {
        public void Configure(EntityTypeBuilder<Dentista> builder)
        {
            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            builder.ComplexProperty(p => p.Email, accion =>
            {
                accion.Property(e => e.Valor).HasColumnName("Email")
                .HasMaxLength(100)
                .IsRequired();
            });
                
        }
    }
}
