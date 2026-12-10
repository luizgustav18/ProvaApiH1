using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services
{
    public class InstrumentosService(IInstrumentosRepository repository) : IInstrumentosServices
    {
        public IReadOnlyList<Instrumentos> Listar() => repository.Listar();

        public IReadOnlyList<Instrumentos> BuscarPorId() => repository.BuscarPorId();

        public IReadOnlyList<Instrumentos> BuscarPorCategoria() => repository.BuscarPorCategoria();

        public void Adicionar(Instrumentos instrumentos)
        {
            repository.Adicionar(instrumentos);
        }

        public void Atualizar(int id, Instrumentos instrumentos)
        {
            repository.BuscarPorId(id);

        }

        public void Excluir(int id) => repository.Excluir();

    }
}
