using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IInstrumentosServices
    {
        IReadOnlyList<Instrumentos> Listar();
        IReadOnlyList<Instrumentos> BuscarPorCategoria(string categoria);
        Instrumentos? BuscarPorId(int id);
        public void Atualizar(int id );
        public void Excluir();
        public void Adicionar(Instrumentos instrumentos);
        bool Excluir(int id);
        bool Atualizar(int id, Instrumentos instrumentos);
    }
}
