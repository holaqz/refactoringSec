using Refactoring.Models.Pagination;

public interface ISeatCategoryService
{
    Task<SeatCategory> CreateAsync(SeatCategoryCreate seatCategoryCreate);
    Task<PaginationResponse<SeatCategory>> GetListAsync(PaginationParams paginationParams);

    Task<SeatCategory> GetByIdAsync(Guid id);

    Task<SeatCategory> EditAsync(SeatCategoryUpdate hallUpdate, Guid id);

    Task<bool> DeleteAsync(Guid id);

    Task<List<SeatCategory>> GetCategoriesBySeatIdAsync<T>(List<T> seats, Func<T, Guid> categoryIdSelector);


}