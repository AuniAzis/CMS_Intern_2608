using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using Microsoft.EntityFrameworkCore.Internal;

namespace CMS_Business.Repository
{
    public class TktTicketRepository : ITktTicketRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly IPublicHolidayRepository _publicHolidayRepository;
        private readonly ITktTicketUpdateRepository _tktTicketUpdateRepository;

        public TktTicketRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, IPublicHolidayRepository publicHolidayRepository, ITktTicketUpdateRepository tktTicketUpdateRepository)
        {
            _context = context;
            _mapper = mapper;
            _publicHolidayRepository = publicHolidayRepository;
            _tktTicketUpdateRepository = tktTicketUpdateRepository;

        }

        public async Task<TktTicketDTO> Create(TktTicketDTO objDTO)
        {

            if (objDTO == null)
            {
                throw new ArgumentNullException(nameof(objDTO), "Provided ticket DTO cannot be null.");
            }

            var obj = _mapper.Map<TktTicketDTO, TktTicket>(objDTO);
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.TktTickets.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<TktTicket, TktTicketDTO>(addedObj.Entity);
            }
        }

        public async Task<TktTicketDTO> Update(TktTicketDTO objDTO)
        {
            if (objDTO == null)
            {
                throw new ArgumentNullException(nameof(objDTO), "Provided ticket objDTO cannot be null.");
            }

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TktTickets.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Priority = objDTO.Priority;
                    objFromDb.Title = objDTO.Title;
                    objFromDb.TktRefNum = objDTO.TktRefNum;
                    objFromDb.Description = objDTO.Description;

                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.WIPDate = objDTO.WIPDate;
                    objFromDb.CompletedDate = objDTO.CompletedDate;

                    objFromDb.DateOfNextAction = objDTO.DateOfNextAction;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.IsClosed = objDTO.IsClosed;
                    objFromDb.LatestReminderLevel = objDTO.LatestReminderLevel;
                    objFromDb.Remarks = objDTO.Remarks;

                    objFromDb.AssignedToUserId = objDTO.AssignedToUserId;
                    objFromDb.RaisedByUserId = objDTO.RaisedByUserId;

                    objFromDb.TktCategoryId = objDTO.TktCategoryId;
                    //objFromDb.TktCategory = objDTO.TktCategory;

                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TktTicket, TktTicketDTO>(objFromDb);
                }
                return objDTO;
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktTickets.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TktTickets.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<TktTicketDTO> GetById(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktTickets.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TktTicket, TktTicketDTO>(obj);
                }
                return new TktTicketDTO();
            }
        }

        //public async Task<IEnumerable<TktTicketDTO>> GetAllActive()
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var data = await _db.TktTickets
        //            .Where(i => i.IsClosed == false)
        //            .OrderByDescending(o => o.CreatedDate)
        //            .ToListAsync();

        //        return _mapper.Map<IEnumerable<TktTicket>, IEnumerable<TktTicketDTO>>(data);
        //    }
        //}

        public async Task<IEnumerable<TktTicketDTO>> GetAll_Tickets()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var tickets = await _db.TktTickets
                                       .OrderByDescending(o => o.CreatedDate)
                                       .ToListAsync();

                var ticketDTOs = _mapper.Map<IEnumerable<TktTicket>, IEnumerable<TktTicketDTO>>(tickets);

                return ticketDTOs;
            }
        }

        public async Task<IEnumerable<TktTicketDTO>> GetAll_Active()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var tickets = await _db.TktTickets
                                       .Where(i => i.IsClosed == false)
                                       .OrderByDescending(o => o.CreatedDate)
                                       .ToListAsync();

                var ticketDTOs = _mapper.Map<IEnumerable<TktTicket>, IEnumerable<TktTicketDTO>>(tickets);

                return ticketDTOs;
            }
        }

        public async Task<IEnumerable<TktTicketDTO>> GetAll_Closed() //Closed
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktTickets.Where(o => o.IsClosed == true).ToListAsync();
                return _mapper.Map<IEnumerable<TktTicket>, IEnumerable<TktTicketDTO>>(data);
            }
        }

        public async Task<IEnumerable<TktTicketDTO>> GetAllAssignedOrRaisedbyUserId_Active(Guid userId) //ticket Open
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktTickets
                    .Where(i => ((i.RaisedByUserId == userId || i.AssignedToUserId == userId) && i.IsClosed == false))
                    .OrderByDescending(i => i.UpdatedDate)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<TktTicket>, IEnumerable<TktTicketDTO>>(data);
            }
        }

        public async Task<IEnumerable<TktTicketDTO>> GetAllAssignedOrRaisedbyUserId_Closed(Guid userId)  //ticket closed
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktTickets
                    .Where(i => ((i.RaisedByUserId == userId || i.AssignedToUserId == userId) && i.IsClosed == true))
                    .OrderByDescending(i => i.CreatedDate)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<TktTicket>, IEnumerable<TktTicketDTO>>(data);
            }
        }

        public async Task<IEnumerable<TktTicketDTO>> GetAllWithTktCategoryId(int tktCategoryId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktTickets.Where(p => p.TktCategoryId == tktCategoryId).ToListAsync();
                return _mapper.Map<IEnumerable<TktTicket>, IEnumerable<TktTicketDTO>>(data);
            }

        }

        
        // Helper Method
        public async Task<int> GetNextId()
        {
            using ApplicationDbContext db = _context.CreateDbContext();
            {
                if (await db.TktTickets.AnyAsync())
                {
                    return await db.TktTickets.MaxAsync(t => t.Id) + 1;
                }
                else
                {
                    return 1; // If the table is empty, start with ID 1
                }
            }
        }

        // Azure Function - Email Reminder
        public async Task<IEnumerable<TktTicketDTO>> GetAll_OpenTickets()
        {
            using var db = await _context.CreateDbContextAsync();
            var currentDate = DateTime.UtcNow.AddHours(8);
            var oneWorkingDayAgo = await _publicHolidayRepository.CalculateWorkingDaysAgo(currentDate, 1);


            var openTickets = await db.TktTickets
                .AsNoTracking() // Read-only, faster 
                .Include(t => t.TktCategory) // For manager alerts
                .Where(t => t.Status == "Open" && t.CreatedDate <= oneWorkingDayAgo)
                .OrderByDescending(o => o.CreatedDate)
                .Select(t => new TktTicketDTO
                {
                    Id = t.Id,
                    TktRefNum = t.TktRefNum,
                    AssignedToUserId = t.AssignedToUserId,
                    Title = t.Title,
                    CreatedDate = t.CreatedDate,
                    Status = t.Status,
                    LatestReminderLevel = t.LatestReminderLevel,
                    TktCategoryId = t.TktCategoryId,
                    TktCategory = new TktCategoryDTO
                    {
                        AspNetUserId_Manager = t.TktCategory.AspNetUserId_Manager
                    }
                })
                .ToListAsync();

            return openTickets;
        }


        // Updates the last reminder level for a specific ticket.
        public async Task UpdateTicketReminderLevel(int ticketId, int reminderLevel)
        {
            using var db = await _context.CreateDbContextAsync();
            var ticket = await db.TktTickets.FindAsync(ticketId);
            if (ticket != null)
            {
                ticket.LatestReminderLevel = reminderLevel;
                await db.SaveChangesAsync();
            }
        }

    }
}
