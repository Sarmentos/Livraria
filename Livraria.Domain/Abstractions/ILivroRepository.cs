using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Livraria.Domain.Abstractions
{
    public interface ILivroRepository
    {
        Task<IEnumerable<Livro>> ObterLivros();
        Task<Livro?> ObterLivro(int id);
        Task<Livro> AdicionarLivro(Livro livro);
        Task RemoverLivro(int id);
        Task AtualizarLivro(Livro livro);
    }
}