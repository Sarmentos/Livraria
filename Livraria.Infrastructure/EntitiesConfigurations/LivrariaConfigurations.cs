using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Livraria.Infrastructure.EntitiesConfigurations
{
    internal class LivrariaConfigurations: IEntityTypeConfiguration<Livro>
    {
        public void Configure(EntityTypeBuilder<Livro> builder)
        {
            builder.HasKey(l => l.LivroId);
            builder.Property(l => l.Titulo).IsRequired().HasMaxLength(100);
            builder.Property(l => l.Autor).IsRequired().HasMaxLength(50);
            builder.Property(l => l.Editora).IsRequired().HasMaxLength(50);
            builder.Property(l => l.AnoPublicacao).IsRequired();
        }
    }
}