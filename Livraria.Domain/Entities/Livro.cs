using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Livraria.Domain.Entities
{
    public class Livro
    {
        public int LivroId { get; set; }
        
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(150)]
        public string? Titulo { get; set; }
        
        [Required(ErrorMessage = "O autor é obrigatório.")]
        [StringLength(200)]
        public string? Autor { get; set; }
        
        [Required(ErrorMessage = "A data de lançamento é obrigatória.")]
        public DateTime Lancamento { get; set; }
        
        [Required(ErrorMessage = "A capa é obrigatória.")]
        [StringLength(255)]
        public string? Capa { get; set; }
        
        [Required(ErrorMessage = "A editora é obrigatória.")]
        [EnumDataType(typeof(Editora), ErrorMessage = "A editora deve ser um valor válido.")]
        public Editora Editora { get; set; }
        
        [Required(ErrorMessage = "A categoria é obrigatória.")]
        [EnumDataType(typeof(Categoria), ErrorMessage = "A categoria deve ser um valor válido.")]
        public Categoria Categoria { get; set; }

        public Livro( int livroId, string? titulo, string? autor, DateTime lancamento, string? capa, Editora editora, Categoria categoria)
        {
            LivroId = livroId;
            Titulo = titulo;
            Autor = autor;
            Lancamento = lancamento;
            Capa = capa;
            Editora = editora;
            Categoria = categoria;
        }
    }
}