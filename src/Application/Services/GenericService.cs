using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;

namespace Services
{
    public class GenericService<TEntity, TKey, TDto>
        : IGenericService<TEntity, TKey, TDto>
        where TEntity : BaseEntity<TKey>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly Func<TDto, TEntity> _mapToEntity;
        private readonly Func<TEntity, TDto> _mapToDto;

        public GenericService(
            IUnitOfWork unitOfWork,
            Func<TDto, TEntity> mapToEntity,
            Func<TEntity, TDto> mapToDto)
        {
            _unitOfWork = unitOfWork;
            _mapToEntity = mapToEntity;
            _mapToDto = mapToDto;
        }

        public async Task<int> AddAsync(TDto dto, CancellationToken cancellationToken = default)
        {
            var entity = _mapToEntity(dto);
            var repo = _unitOfWork.GetRepository<TEntity, TKey>();

            await repo.AddAsync(entity);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.GetRepository<TEntity, TKey>();
            var entity = await repo.GetByIdAsync(key);

            if (entity is null)
                return false;

            repo.Delete(entity);
            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0;
        }



        public async Task<IEnumerable<TDto>> GetAllAsync( CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.GetRepository<TEntity, TKey>();
            var entities = await repo.GetAllAsync();

            return entities.Select(e => _mapToDto(e));
        }

        public async Task<TDto?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.GetRepository<TEntity, TKey>();
            var entity = await repo.GetByIdAsync(id);

            return entity is null ? default : _mapToDto(entity);
        }

        public async Task<int> UpdateAsync(TDto dto, CancellationToken cancellationToken = default)
        {
            var entity = _mapToEntity(dto);
            var repo = _unitOfWork.GetRepository<TEntity, TKey>();

            repo.Update(entity);
            return await _unitOfWork.SaveChangesAsync();
        }




        /* With Specification */

        public async Task<IEnumerable<TDto>> GetAllAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken cancellationToken = default)
        {
            var repo = _unitOfWork.GetRepository<TEntity, TKey>();
            var entities = await repo.GetAllAsync(Spec);

            return entities.Select(e => _mapToDto(e));
        }
    }
}