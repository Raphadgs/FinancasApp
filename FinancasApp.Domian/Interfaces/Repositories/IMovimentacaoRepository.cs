using System;
using System.Collections.Generic;
using System.Text;
using FinancasApp.Domian.Entities;

namespace FinancasApp.Domian.Interfaces.Repositories
{
    /// <summary>
    /// Interface para métodos de repositório de movimentação.
    /// </summary>
    public interface IMovimentacaoRepository : IBaseRepository<Movimentacao>
    {
        List<Movimentacao> GetByDatas(DateTime DataMin, DateTime DataMax);
    }
}
