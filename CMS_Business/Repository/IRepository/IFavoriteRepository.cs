using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IFavoriteRepository
    {
        public Task<FavoriteDTO> Create(FavoriteDTO objDTO);
        public Task<FavoriteDTO> Create(Guid userId, string objectTableName, int objectId);
        public Task<FavoriteDTO> Update(FavoriteDTO objDTO);
        public Task<int> Delete(int id);
        public Task<FavoriteDTO> Get(int id);
        public Task<IEnumerable<FavoriteDTO>> GetAll();
        
        public Task<IEnumerable<FavoriteDTO>> GetUserFavorites(Guid userId, string objectTableName);

    }
}
