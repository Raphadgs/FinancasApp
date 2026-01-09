using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using FinancasApp.Infra.Data.Mappings;
using Microsoft.EntityFrameworkCore;

namespace FinancasApp.Infra.Data.Contexts
{
    /// <summary>
    /// Classe de contexto para acesso ao banco de dados atraves do Entity Framework Core.
    /// </summary>
    public class DataContext : DbContext
    {
        public IEnumerable<object> Movimentacoes { get; internal set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configura a string de conexao com o banco de dados.
            optionsBuilder.UseSqlServer("Data Source = localhost, 1434; Initial Catalog = master; User ID = sa; Password = Coti@2025; Encrypt = False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Adicionar as classes de mapaemento e entidades
            modelBuilder.ApplyConfiguration(new CategoriaMap());
           
        }
    }
}
