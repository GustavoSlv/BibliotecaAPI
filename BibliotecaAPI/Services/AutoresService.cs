using BibliotecaAPI.Context;
using BibliotecaAPI.Dtos.AutorDto;
using BibliotecaAPI.Dtos.LivroDto;
using BibliotecaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Services
{
    public class AutoresService
    {
        private readonly AppDbContext _context;

        public AutoresService(AppDbContext context)
        {
            _context = context;
        }


        public IQueryable<Autor> MontarConsulta(AutorQueryStringDto queryDto)
        {
            var query = _context.Autores.AsQueryable();

            
            //Filtro
            if (!string.IsNullOrEmpty(queryDto.nome))
            {
                query = query.Where(a => a.Nome.Contains(queryDto.nome));
            }

            return query;
        }

        public async Task<RespostaGetAutoresDto> GetAutoresAsync( AutorQueryStringDto queryDto)
        {
            var query = MontarConsulta(queryDto);

            var listaAutorDto = await query
                .OrderBy(a => a.Id)
                .Skip((queryDto.PageNumber - 1) * queryDto.PageSize)
                .Take(queryDto.PageSize)
                .Select(a => new AutorReadDto
                {
                    Id = a.Id,
                    Nome = a.Nome
                })
                .ToListAsync();


            //Configuração da resposta com informações de paginação
            var totalAutores = await query.CountAsync();
            var paginaAtual = queryDto.PageNumber;
            var tamanhoPagina = queryDto.PageSize;
            var totalPaginas = (int)Math.Ceiling((double)totalAutores / queryDto.PageSize);

            RespostaGetAutoresDto respota = new RespostaGetAutoresDto
            {
                TotalAutores = totalAutores,
                PaginaAtual = paginaAtual,
                TamanhoPagina = tamanhoPagina,
                TotalPaginas = totalPaginas,
                Autores = listaAutorDto
            };

            return respota;

        }


        public async Task<List<AutorReadDto>> ObterAutoresParaExportacaoAsync(AutorQueryStringDto queryDto)
        {
            var query = MontarConsulta(queryDto);

            var listaAutorDto = await query
                .OrderBy(a => a.Id)
                .Skip((queryDto.PageNumber - 1) * queryDto.PageSize)
                .Take(queryDto.PageSize)
                .Select(a => new AutorReadDto
                {
                    Id = a.Id,
                    Nome = a.Nome
                })
                .ToListAsync();

            return listaAutorDto;
        }



        public async Task<AutorReadDto> GetAutorAsync(int id)
        {
            var autor = await _context.Autores.FindAsync(id);

            if (autor is null)
            {
                return null;
            }

            AutorReadDto autorDto = new AutorReadDto { Id = autor.Id, Nome = autor.Nome };

            return autorDto;
        }


        public async Task<AutorReadDto> PostAutorAsync(AutorCreateDto dto)
        {
            Autor autor = new Autor { Nome = dto.Nome };

            await _context.Autores.AddAsync(autor);
            await _context.SaveChangesAsync();


            AutorReadDto autorDto = new AutorReadDto { Id = autor.Id, Nome = autor.Nome };

            return autorDto;

        }



        public async Task<AutorReadDto> PutAutorAsync(int id, AutorUpdateDto dto)
        {
            var autorExistente = await _context.Autores.FirstOrDefaultAsync(a => a.Id == id);

            if (autorExistente is null)
            {
                return null;
            }

            autorExistente.Nome = dto.Nome;

            await _context.SaveChangesAsync();

            AutorReadDto autorDto = new AutorReadDto { Id = autorExistente.Id, Nome = autorExistente.Nome };


            return autorDto;
        }




        public async Task<(bool sucesso, string? msgErro)> DeleteAutorAsync(int idAutor)

        {
            //Verifica se o autor existe antes de deletar
            
            var autorExistente = await _context.Autores.FirstOrDefaultAsync(a => a.Id == idAutor);

            if (autorExistente is null)
            {
                return (false, "Autor não encontrado.");
            }


            //Verifica se o autor existe e se possui livros associados antes de deletar
            var livrosDoAutor = await _context.Livros.AnyAsync(l => l.AutorId == idAutor);
            
            if (livrosDoAutor)
            {
                return (false, "Não é possível excluir o autor, pois existem livros associados a ele.");
            }


            _context.Remove(autorExistente);
            await _context.SaveChangesAsync();

            return (true, null);
        }


    }
}
