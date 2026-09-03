using CMS_Business.Repository.IRepository;
using AutoMapper;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository
{
    public class AnnouncementRepository : IAnnouncementRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        
        public AnnouncementRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<AnnouncementDTO> Create_Announcement(AnnouncementDTO objDTO)
        {
            if (objDTO == null)
            {
                throw new ArgumentNullException(nameof(objDTO), "Provided Announcement DTO cannot be null.");
            }

            var obj = _mapper.Map<AnnouncementDTO, Announcement>(objDTO);
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addeddObj = _db.Announcements.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<Announcement, AnnouncementDTO>(addeddObj.Entity);
            }
        }

        public async Task<AnnouncementDTO> Update_Announcement(AnnouncementDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.Announcements.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Title = objDTO.Title;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.IsPublicAnnouncement = objDTO.IsPublicAnnouncement;

                    objFromDb.ExpiryDate = objDTO.ExpiryDate;
                    objFromDb.IsExpired = objDTO.IsExpired;

                    objFromDb.DateCreated = objDTO.DateCreated;
                    objFromDb.DateUpdated = objDTO.DateUpdated;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;


                    _db.Announcements.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<Announcement, AnnouncementDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> Delete_Announcement(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Announcements.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.Announcements.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<AnnouncementDTO>> GetAll_Annoucement()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Announcements.ToListAsync();
                return _mapper.Map<IEnumerable<Announcement>, IEnumerable<AnnouncementDTO>>(data);

            }
        }

        public async Task<IEnumerable<AnnouncementDTO>> GetAll_ActiveAnnouncements()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var activeAnnouncements = await _db.Announcements
                                            .Where(a => a.IsExpired == false)
                                            .OrderByDescending(a => a.DateCreated)
                                            .ToListAsync();

                var announcementDTOs = _mapper.Map<IEnumerable<Announcement>, IEnumerable<AnnouncementDTO>>(activeAnnouncements);
                return announcementDTOs;
            }
        }
        
        public async Task<IEnumerable<AnnouncementDTO>> GetAll_Active_Public_Announcements()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var activeAnnouncements = await _db.Announcements
                                            .Where(a =>(a.IsPublicAnnouncement == true && a.IsExpired == false))
                                            .OrderByDescending(a => a.DateCreated)
                                            .ToListAsync();

                var announcementDTOs = _mapper.Map<IEnumerable<Announcement>, IEnumerable<AnnouncementDTO>>(activeAnnouncements);
                return announcementDTOs;
            }
        }

        public async Task<IEnumerable<AnnouncementDTO>> GetAll_Active_Internal_Announcements()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var activeAnnouncements = await _db.Announcements
                                            .Where(a => (a.IsPublicAnnouncement == false && a.IsExpired == false))
                                            .OrderByDescending(a => a.DateCreated)
                                            .ToListAsync();

                var announcementDTOs = _mapper.Map<IEnumerable<Announcement>, IEnumerable<AnnouncementDTO>>(activeAnnouncements);
                return announcementDTOs;
            }
        }



    }
}
