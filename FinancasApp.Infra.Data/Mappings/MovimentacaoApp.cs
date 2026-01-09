using System;
using System.Collections.Generic;
using System.Text;
using FinancasApp.Domian.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancasApp.Infra.Data.Mappings
{
    /// <summary>
    /// Classe de mapeamento para a entidade Movimentacao.
    /// </summary>
    public class MovimentacaoApp : IEntityTypeConfiguration<Movimentacao>
    {
        public void Configure(EntityTypeBuilder<Movimentacao> builder)
        {
            //nome tabela
            builder.ToTable("MOVIMENTACOES");

            //chaeve primaria
            builder.HasKey(m => m.Id);

            //propriedades
            builder.Property(m => m.Id).HasColumnName("ID");
            builder.Property(m => m.Nome).HasColumnName("NOME").HasMaxLength(150);
            builder.Property(m => m.Data).HasColumnName("DATA").HasColumnType("date");
            builder.Property(m => m.Valor).HasColumnName("VALOR").HasColumnType("decimal(10,2)");
            builder.Property(m => m.Tipo).HasColumnName("TIPO").HasColumnType("int");
            builder.Property(m => m.CategoriaId).HasColumnName("CATEGORIA_ID");

            //relacionamentos
            builder.HasOne(m => m.Categoria)
                   .WithMany(c => c.Movimentacoes)
                   .HasForeignKey(m => m.CategoriaId);
        }
    }
}
