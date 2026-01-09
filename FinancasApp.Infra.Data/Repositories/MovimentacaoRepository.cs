using System;
using System.Collections.Generic;
using System.Text;
using FinancasApp.Domian.Entities;
using FinancasApp.Domian.Interfaces.Repositories;
using FinancasApp.Infra.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace FinancasApp.Infra.Data.Repositories
{
    /// <summary>
    /// Classe para implementar o repositório de movimentações.
    /// </summary>
    public class MovimentacaoRepository : BaseRepository<Movimentacao>, IMovimentacaoRepository
    {
        public List<Movimentacao> GetByDatas(DateTime DataMin, DateTime DataMax)
        {
            using (var dataContext = new DataContext())
            {
                return dataContext
                    .Set<Movimentacao>() //Consulta de movimentações
                    .Include(m => m.Categoria) //Junção para trazer a categoria relacionada
                    .Where(m => m.Data >= DataMin && m.Data <= DataMax) //Filtro por data
                    .OrderBy(m => m.Data) //Ordenação por data
                    .ToList();
            }
        }
    }
}
