using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IGenericService<TEntity , TKey ,TDto> 
    {
        public Task<IEnumerable<TDto>> GetAll();
        public Task<TDto> GetByd( TKey Id);
        public Task<int> Add (TDto entity);
        public Task<int> Update (TDto entity);
        public Task<bool> Delete(TKey Id);
            
    }
}
