using System;
using System.Collections.Generic;
using System.Text;

namespace FinancasApp.Domian.Entities
{
    /// <summary>
    /// Modelo de entidade para Categoria de movimentação financeira.
    /// </summary>
    public class Categoria
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;

        #region Relacionamentos

        public List<Movimentacao>? Movimentacoes { get; set; }

        #endregion
    }
}
