using AutoMapper;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Azure.Storage.Sas;
using System.Reflection.Metadata.Ecma335;
using Microsoft.VisualBasic;

namespace CMS_Business.Repository
{
    public class FinDocsRepository : IFinDocsRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        // private readonly IConfiguration _configuration;

        //public FinDocsRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, IConfiguration configuration)
        public FinDocsRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            // _configuration = configuration;
        }

        // ==== FINANCE DOCS UPLOADS =====
        #region FINANCE DOCS 
        //public async Task<FinDocsListDTO> CreateFinDocs(FinDocsListDTO objDTO)
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var obj = _mapper.Map<FinDocsListDTO, FinDocsList>(objDTO);
        //        var addedObj = _db.FinDocsLists.Add(obj);
        //        await _db.SaveChangesAsync();

        //        return _mapper.Map<FinDocsList, FinDocsListDTO>(addedObj.Entity);
        //    }
        //}

        public async Task<FinDocsListDTO> CreateFinDocs(FinDocsListDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                // Before adding the new document, check the document category name
                if (objDTO.FinDocsCategoryId != null)
                {
                    var category = await _db.FinDocsCategories.FirstOrDefaultAsync(c => c.Id == objDTO.FinDocsCategoryId.Value);
                    if (category != null && category.DocTypeName.ToLower().Contains("receipt"))
                    {
                        objDTO.DocumentDueDate = null;  // Set DueDate to null if category contains "Receipt"
                    }
                }

                var obj = _mapper.Map<FinDocsListDTO, FinDocsList>(objDTO);
                var addedObj = _db.FinDocsLists.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<FinDocsList, FinDocsListDTO>(addedObj.Entity);
            }
        }

        public async Task<FinDocsListDTO> UpdateFinDocs(FinDocsListDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.FinDocsLists.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.FileName = objDTO?.FileName;
                    objFromDb.BillRefNo = objDTO.BillRefNo;
                    objFromDb.PaymentStatus = objDTO.PaymentStatus;
                    objFromDb.EmailReminderToStudent = objDTO?.EmailReminderToStudent;
                    objFromDb.InstallmentMode = objDTO?.InstallmentMode;

                    objFromDb.DocumentDate = objDTO?.DocumentDate;
                    // Check if the document type contains the word "Receipt" and set DueDate to null
                    if (objFromDb.FinDocsCategory != null && objFromDb.FinDocsCategory.DocTypeName.ToLower().Contains("receipt"))
                    {
                        objFromDb.DocumentDueDate = null;
                    }
                    else
                    {
                        objFromDb.DocumentDueDate = objDTO?.DocumentDueDate;
                    }
                    objFromDb.InvoiceAmount = objDTO?.InvoiceAmount;
                    objFromDb.AmountDue = objDTO?.AmountDue;

                    objFromDb.DateCreated = objDTO.DateCreated;
                    objFromDb.DateUpdated = objDTO.DateUpdated;
                    objFromDb.CreatedByUserId = objDTO?.CreatedByUserId;

                    objFromDb.FinDocsCategory = objDTO.FinDocsCategory;
                    objFromDb.FinDocsCategoryId = objDTO?.FinDocsCategoryId;
                    objFromDb.Student = objDTO.Student;
                    objFromDb.StudentId = objDTO?.StudentId;
                    objFromDb.Enrollment = objDTO.Enrollment;
                    objFromDb.EnrollmentId = objDTO.EnrollmentId;
                    objFromDb.Programme = objDTO.Programme;
                    objFromDb.ProgrammeId = objDTO?.ProgrammeId;
                    objFromDb.Intake = objDTO.Intake;
                    objFromDb.IntakeId = objDTO?.IntakeId;
                    objFromDb.Semester = objDTO?.Semester;
                    objFromDb.SemesterId = objDTO?.SemesterId;

                    _db.FinDocsLists.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<FinDocsList, FinDocsListDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> DeleteFinDocs(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.FinDocsLists.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.FinDocsLists.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<FinDocsListDTO>> GetAllFinDocs()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.FinDocsLists.ToListAsync();
                return _mapper.Map<IEnumerable<FinDocsList>, IEnumerable<FinDocsListDTO>>(data);

            }
        }

   
       //pass currentUserEmail to this method, and compare with Student table
        public async Task<IEnumerable<FinDocsListDTO>> GetAllFinDocsAssignedToUserEmail(string currentUserEmail)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                // First, retrieve the student based on the email
                var student = await _db.Students.FirstOrDefaultAsync(s => s.VitroxEmail == currentUserEmail);

                if (student == null)
                {
                    // Handle the case where no student is found for the given email
                    return new List<FinDocsListDTO>();
                }

                // Then, retrieve the financial documents based on the student's ID
                var data = await _db.FinDocsLists.Where(u => u.StudentId == student.Id).ToListAsync();

                return _mapper.Map<IEnumerable<FinDocsList>, IEnumerable<FinDocsListDTO>>(data);
            }
        }

        public async Task<List<FinDocsListDTO>> GetFinDocsListWithDetails()
        {
            using (var _db = _context.CreateDbContext())
            {
                var finDocsList = await (from fd in _db.FinDocsLists
                                         join st in _db.Students on fd.StudentId equals st.Id
                                         join e in _db.Enrollments on fd.EnrollmentId equals e.Id
                                         join p in _db.Programmes on fd.ProgrammeId equals p.Id
                                         join sem in _db.Semesters on fd.SemesterId equals sem.Id
                                         join i in _db.Intakes on fd.IntakeId equals i.Id
                                         select new FinDocsListDTO
                                         {
                                             Id = fd.Id,
                                             FileName = fd.FileName,
                                             BillRefNo = fd.BillRefNo,
                                             PaymentStatus = fd.PaymentStatus,
                                             EmailReminderToStudent = fd.EmailReminderToStudent,
                                             InstallmentMode = fd.InstallmentMode,
                                             DocumentDate = fd.DocumentDate,
                                             DocumentDueDate = fd.DocumentDueDate,
                                             InvoiceAmount = fd.InvoiceAmount,
                                             AmountDue = fd.AmountDue,
                                             DateCreated = fd.DateCreated,
                                             DateUpdated = fd.DateUpdated,
                                             CreatedByUserId = fd.CreatedByUserId,

                                             // Navigation properties
                                             FinDocsCategoryId = fd.FinDocsCategoryId,
                                             FinDocsCategory = fd.FinDocsCategory,
                                             SemesterId = fd.SemesterId,
                                             Semester = sem,
                                             StudentId = fd.StudentId,
                                             Student = st,
                                             EnrollmentId = fd.EnrollmentId,
                                             Enrollment = e,
                                             ProgrammeId = fd.ProgrammeId,
                                             Programme = p,
                                             IntakeId = fd.IntakeId,
                                             Intake = i
                                         })
                                         .ToListAsync();

                return finDocsList;
            }
        }


        #endregion

        #region FINANCE EMAIL NOTIFICATION - AZURE TIMER TRIGGER

        public async Task<IEnumerable<object>> GetPaymentDueList()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var currentDate = DateTime.Today;

                var result = from finDoc in _db.FinDocsLists
                             join semester in _db.Semesters on finDoc.SemesterId equals semester.Id
                             join student in _db.Students on finDoc.StudentId equals student.Id
                             where semester.StartDate <= currentDate &&
                                   semester.EndDate >= currentDate &&
                                   finDoc.PaymentStatus == "Pending" &&
                                   finDoc.EmailReminderToStudent == false &&
                                   finDoc.DocumentDueDate.HasValue && finDoc.DocumentDueDate.Value.AddDays(-7) <= currentDate
                             select new
                             {
                                 SemesterName = semester.Name,
                                 VitroxEmail = student.VitroxEmail,
                                 PaymentStatus = finDoc.PaymentStatus,
                                 EmailReminderToStudent = finDoc.EmailReminderToStudent,
                                 DueDate = finDoc.DocumentDueDate

                             };

                return await result.ToListAsync();
            }
        }

        //public async Task<IEnumerable<object>> GetPaymentDueList2()
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    return await _db.FinDocsLists
        //                    .Where(finDoc => finDoc.PaymentStatus == "Pending")
        //                    .Select(finDoc => new
        //                    {
        //                        finDoc.FileName,
        //                        finDoc.PaymentStatus,
        //                        finDoc.DueDate
        //                    })
        //                    .ToListAsync();
        //}

        public async Task<IEnumerable<object>> GetPaymentDueList2()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from f in _db.FinDocsLists
                             where f.PaymentStatus.ToLower() == "pending"
                             select new
                             {
                                 FileName = f.FileName,
                                 PaymentStatus = f.PaymentStatus
                             };
                return await result.ToListAsync();

            }
        }

        public async Task<IEnumerable<object>> GetPaymentDueList3()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var currentDate = DateTime.Today;

                var result = from finDoc in _db.FinDocsLists
                             join semester in _db.Semesters on finDoc.SemesterId equals semester.Id
                             join student in _db.Students on finDoc.StudentId equals student.Id
                             where semester.StartDate <= currentDate &&
                                   semester.EndDate >= currentDate &&
                                   finDoc.PaymentStatus == "Pending" &&
                                   finDoc.EmailReminderToStudent == false 
                             select new
                             {
                                 SemesterName = semester.Name,
                                 VitroxEmail = student.VitroxEmail,
                                 PaymentStatus = finDoc.PaymentStatus,
                                 EmailReminderToStudent = finDoc.EmailReminderToStudent,
                                 DueDate = finDoc.DocumentDueDate

                             };

                return await result.ToListAsync();
            }
        }

        #endregion

        #region FINANCE RECONCILIATION

        public async Task<List<FinanceReconciliationDTO>> GetReconciliationReport()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await (from fd in _db.FinDocsLists
                                   join st in _db.Students on fd.StudentId equals st.Id into stJoin
                                   from st in stJoin.DefaultIfEmpty()
                                   join sem in _db.Semesters on fd.SemesterId equals sem.Id into semJoin
                                   from sem in semJoin.DefaultIfEmpty()
                                   join ssf in _db.StudentSemesterFees on fd.StudentSemesterFeeId equals ssf.Id into ssfJoin
                                   from ssf in ssfJoin.DefaultIfEmpty()
                                   select new FinanceReconciliationDTO
                                   {
                                       FinDocsListId = fd.Id,
                                       FileName = fd.FileName,
                                       BillRefNo = fd.BillRefNo,
                                       StudentId = fd.StudentId,
                                       StudentName = st != null ? st.FormalName : null,
                                       StudentNumber = st != null ? st.StudentNumber : null,
                                       SemesterId = fd.SemesterId,
                                       SemesterName = sem != null ? sem.Name : null,
                                       FinDocsPaymentStatus = fd.PaymentStatus,
                                       StudentSemesterFeeId = fd.StudentSemesterFeeId,
                                       LinkedFeeStatus = ssf != null ? ssf.PaymentStatus : null,
                                       IsLinked = fd.StudentSemesterFeeId != null,
                                       IsMismatched = ssf != null && ssf.PaymentStatus != fd.PaymentStatus
                                   })
                                  .ToListAsync();
                return data;
            }
        }

        #endregion
    }
}
