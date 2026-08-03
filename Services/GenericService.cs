using AutoMapper;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Services;

public class GenericService<TEntity, TDto, TCreateDto, TUpdateDto>
    : IGenericService<TDto, TCreateDto, TUpdateDto>
    where TEntity : class
{
    protected readonly IGenericRepository<TEntity> _repository;
    protected readonly IMapper _mapper;

    public GenericService(
        IGenericRepository<TEntity> repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public virtual async Task<TDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return default;

        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task<TDto> CreateAsync(TCreateDto dto)
    {
        var entity = _mapper.Map<TEntity>(dto);

        await _repository.AddAsync(entity);
        await _repository.SaveAsync();

        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task<bool> UpdateAsync(int id, TUpdateDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return false;

        _mapper.Map(dto, entity);

        await _repository.UpdateAsync(entity);
        await _repository.SaveAsync();

        return true;
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return false;

        await _repository.DeleteAsync(entity);
        await _repository.SaveAsync();

        return true;
    }
}