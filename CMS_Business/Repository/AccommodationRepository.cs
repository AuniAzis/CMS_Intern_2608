using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class AccommodationRepository : IAccommodationRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _dbaccess;

        public AccommodationRepository(ApplicationDbContext db, IMapper mapper, ISqlDataAccess dataAccess)
        {
            _db = db;
            _mapper = mapper;
            _dbaccess = dataAccess;
        }

        public async Task<AccommodationDTO> Create(AccommodationDTO objDTO)
        {
            var obj = _mapper.Map<AccommodationDTO, Accommodation>(objDTO);
            var addeddObj = _db.Accommodations.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<Accommodation, AccommodationDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.Accommodations.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.Accommodations.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<AccommodationDTO> Get(int id)
        {
            var obj = await _db.Accommodations.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<Accommodation, AccommodationDTO>(obj);
            }
            return new AccommodationDTO();
        }

        public async Task<IEnumerable<AccommodationDTO>> GetAll()
        {
            var data = await _db.Accommodations.ToListAsync();
            return _mapper.Map<IEnumerable<Accommodation>, IEnumerable<AccommodationDTO>>(data);
        }

        public async Task<IEnumerable<AccommodationDTO>> GetBuildingUnitById(int id) =>
            await _dbaccess.LoadDataSQL<AccommodationDTO>(
                @"SELECT Id AS AccommodationId, CONCAT(Building, ' - ', Unit, ' - ', RoomType) AS BuildingUnit
                    FROM dbo.Accommodations 
                    where Id =" + id
                
                );


        // Rooms with a free bed: fewer open stays (no check-out date yet) than beds. Counted from the stays since 2026-11-12;
        // the stored Accommodations.CurrentCapacity it replaced drifted, because pages added to and subtracted from it.
        public async Task<IEnumerable<AccommodationLookup>> GetLookupAvailable() =>
            await _dbaccess.LoadDataSQL<AccommodationLookup>(
                @"SELECT a.Id AS AccommodationId, CONCAT(a.Building, ' - ', a.Unit, ' - ', a.RoomType) AS BuildingUnit
                    FROM dbo.Accommodations a
                    WHERE a.RoomCapacity > (SELECT COUNT(*) FROM dbo.StudentAccommodations s
                                            WHERE s.AccommodationId = a.Id AND s.CheckOutDate IS NULL)"
                );
        
        public async Task<IEnumerable<AccommodationLookup>> GetLookup() =>
            await _dbaccess.LoadDataSQL<AccommodationLookup>(
                @"SELECT Id AS AccommodationId, CONCAT(Building, ' - ', Unit, ' - ', RoomType) AS BuildingUnit
                    FROM dbo.Accommodations"
                );
        
        
        //public async Task<IEnumerable<AccommodationLookup>> GetLookup()
        //{
        //    var data = await _db.Accommodations.OrderBy(o => o.Unit).ToListAsync();
        //    return _mapper.Map<IEnumerable<Accommodation>, IEnumerable<AccommodationLookup>>(data);
        //}

        //public async Task<IEnumerable<CrmEventLookup>> GetLookup() =>
        //    await _db.LoadDataSQL<CrmEventLookup>(
        //        //@"SELECT Id AS CrmEventId, Name + ' on ' + FORMAT(EventDate, 'dd/M/yyyy ') AS Name
        //        @"SELECT Id AS CrmEventId, ISNULL(Name + ' on ' + FORMAT(EventDate, 'dd/M/yyyy '),Name) AS Name
        //        FROM  dbo.CrmEvents
        //        ORDER BY Name"
        //);

        public async Task<AccommodationDTO> Update(AccommodationDTO objDTO)
        {
            var objFromDb = await _db.Accommodations.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.Unit = objDTO.Unit;
                objFromDb.Building = objDTO.Building;                
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.RoomType = objDTO.RoomType;
                objFromDb.RoomCapacity = objDTO.RoomCapacity;
                objFromDb.Price = objDTO.Price;
                objFromDb.Facility = objDTO.Facility;
                objFromDb.Deposit = objDTO.Deposit;
                _db.Accommodations.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Accommodation, AccommodationDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
