using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IInstrumentosRepository
    {
        IReadOnlyList<Instrumentos> Listar();
        IReadOnlyList<Instrumentos> BuscarPorId();
        IReadOnlyList<Instrumentos> BuscarPorCategoria(string categoria);
        Instrumentos? BuscarPorId(int id);
        public void Atualizar(int id);
        public void Excluir(int id);
        public void Adicionar(Instrumentos instrumentos);
        IReadOnlyList<Instrumentos> BuscarPorCategoria();
        void Excluir();
    }
}
