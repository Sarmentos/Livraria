using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Livraria.Domain.Entities;
using Livraria.Domain.Repositories;
using Livraria.Domain.Context;

namespace Livraria.Infrastructure.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ApplicationDbContext _context;

        public LivroRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Livro> AdicionarLivro(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
            return livro;
        }

        public async Task<Livro> AtualizarLivro(Livro livro)
        {
            _context.Livros.Update(livro);
            await _context.SaveChangesAsync();
            return livro;
        }

        public async Task ExcluirLivro(int livroId)
        {
            var livro = await _context.Livros.FindAsync(livroId);
            if (livro != null)
            {
                _context.Livros.Remove(livro);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Livro> ObterLivroPorId(int livroId)
        {
            return await _context.Livros.FindAsync(livroId);
        }

        public async Task<IEnumerable<Livro>> ObterTodosLivros()
        {
            return await _context.Livros.ToListAsync();
        }

        public async Task<Livro> ObterLivroPorId(int livroId)
        {
            await _context.Livros.FindAsync(livroId);
            if (livro == null)
            {
                throw new KeyNotFoundException($"Livro com ID {livroId} não encontrado.");
            }
            return livro;
        }

        public async Task<IEnumerable<Livro>> ObterTodosLivros()
        {
            return await _context.Livros.ToListAsync();
        }
    }
}