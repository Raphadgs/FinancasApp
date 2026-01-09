using System;
using System.Collections.Generic;
using System.Text;
using FinancasApp.Domian.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancasApp.Infra.Data.Mappings
{
    /// <summary>
    /// Classe de mapeamento para a entidade Categoria.
    /// </summary>
    public class CategoriaMap : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            //Nome da Tabela do banco de dados
            builder.ToTable("CATEGORIAS");
            //Chave primaria
            builder.HasKey(c => c.Id);
            //Propriedades
            builder.Property(c => c.Id)
                .HasColumnName("ID");
            builder.Property(c => c.Nome)
                .HasColumnName("NOME")
                .HasMaxLength(100);
        }
    }
}
