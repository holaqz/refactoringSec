using Model.Film;
using Refactoring.Models.Pagination;

public interface IFilmService
{
    Task<PaginationResponse<Film>> GetListAsync(PaginationParams paginationParams);
    Task<Film?> GetByIdAsync(Guid id);
    Task<Film> CreateAsync(CreateFilm dto);
    Task<Film?> UpdateAsync(Guid id, FilmUpdate dto);
    Task<bool> DeleteAsync(Guid id);
}
