namespace StokTakibi.API.Interfaces;

public interface IGenericService<TDto, TCreateDto, TUpdateDto>
{
    Task<TDto?> GetByIdAsync(int id);

    Task<TDto> CreateAsync(TCreateDto dto);

    Task<bool> UpdateAsync(int id, TUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}