using AutoMapper;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class GenericService<TEntity, TKey, TDto>(IUnitOfWork _unitOfWork, IMapper _mapper) : IGenericService<TEntity,TKey, TDto> where TEntity : BaseEntity<TKey>
    {
        public async Task<int> Add(TDto entity)
        {

            var AddedObject = _mapper.Map<TDto, TEntity>(entity);
            var Repo = _unitOfWork.GetRepository<TEntity, TKey>();
            await Repo.AddAsync(AddedObject);
            return await _unitOfWork.SaveChangesAsync();
            

        }

        public async Task<bool> Delete(TKey Key)
        {
            var Repo = _unitOfWork.GetRepository<TEntity, TKey>();
            var Object = await Repo.GetByIdAsync (Key);
            Repo.Delete(Object);
            var Result = await _unitOfWork.SaveChangesAsync();
            return Result > 0 ? true : false;                   //Make Sure Objeect is Deleted Successfully
        }

        public async Task<IEnumerable<TDto>> GetAll()
        { 
            var Repo = _unitOfWork.GetRepository<TEntity, TKey>();
            var AllObjects =  await Repo.GetAllAsync();
            var ReturndInstants = _mapper.Map<IEnumerable<TEntity>, IEnumerable<TDto>>(AllObjects);
            return ReturndInstants;
        }

        public async Task<TDto> GetByd(TKey Id)
        {
            var Repo = _unitOfWork.GetRepository<TEntity, TKey>();
            var Object = await Repo.GetByIdAsync(Id);
            var ReturndInstant = _mapper.Map<TEntity, TDto>(Object);
            return ReturndInstant;
        }

        public Task<int> Update(TDto entity)     // طالما Root Entity الطريقه ذيه تنفع 
        {
            var UpdatedObjects = _mapper.Map<TDto, TEntity>(entity);
            var Repo = _unitOfWork.GetRepository<TEntity, TKey>();
            Repo.Update(UpdatedObjects);
            return _unitOfWork.SaveChangesAsync();

        }

    }
}
