using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_DataAccess;
using CMS_Models;

namespace CMS_Business.Mapper
{
    public partial class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ReverseMap();
            CreateMap<ProductPrice, ProductPriceDTO>().ReverseMap();
            CreateMap<OrderHeaderDTO, OrderHeader>().ReverseMap();
            CreateMap<OrderDetail, OrderDetailDTO>().ReverseMap();
            //CreateMap<OrderDTO, Order>().ReverseMap();
            CreateMap<StudentAddressDTO, StudentAddress>().ReverseMap();
            CreateMap<StudentDTO, Student>().ReverseMap();
            
            //library
            CreateMap<LibItemDTO, LibItem>().ReverseMap();
            CreateMap<LibItem, LibItemLookup>().ForMember(dest => dest.LibItemId, input => input.MapFrom(i => i.Id));
            CreateMap<LibItemTypeDTO, LibItemType>().ReverseMap();
            CreateMap<LibItemType, LibItemTypeLookup>().ForMember(dest => dest.LibItemTypeId, input => input.MapFrom(i => i.Id));
            CreateMap<LibBorrowDTO, LibBorrow>().ReverseMap();
            CreateMap<LibImageStorageDTO, LibImageStorage>().ReverseMap();

            CreateMap<GuestDTO, Guest>().ReverseMap();
            CreateMap<SemesterDTO, Semester>().ReverseMap();
            CreateMap<ProgrammeDTO, Programme>().ReverseMap();
            CreateMap<CourseDTO, Course>().ReverseMap();
            CreateMap<SchoolDTO, School>().ReverseMap();
            CreateMap<School, SchoolLookup>().ForMember(dest => dest.SchoolId, input => input.MapFrom(i => i.Id));
            CreateMap<EducationLevelDTO, EducationLevel>().ReverseMap();
            CreateMap<EducationLevel, EducationLevelLookup>().ForMember(dest => dest.EducationLevelId, input => input.MapFrom(i => i.Id));
            //CreateMap<Programme, ProgrammeLookup>().ForMember(dest => dest.ProgrammeId, input => input.MapFrom(i => i.Id));
            CreateMap<Programme, ProgrammeLookup>()
                .ForMember(dest => dest.ProgrammeId, input => input.MapFrom(i => i.Id))
                .ForMember(dest => dest.Duration, input => input.MapFrom(i => (double?)i.StudyDuration));

            CreateMap<Semester, SemesterLookup>().ForMember(dest => dest.SemesterId, input => input.MapFrom(i => i.Id));
            CreateMap<Course, CourseLookup>().ForMember(dest => dest.CourseId, input => input.MapFrom(i => i.Id));            
            CreateMap<ClassDTO, Class>().ReverseMap();
            CreateMap<Class, ClassLookup>().ForMember(dest => dest.ClassId, input => input.MapFrom(i => i.Id));
            CreateMap<ClassCourseDTO, ClassCourse>().ReverseMap();

            CreateMap<ProgrammeConditionDTO, ProgrammeCondition>().ReverseMap();
            CreateMap<ProgrammeCondition, ProgrammeConditionLookup>()
                .ForMember(dest => dest.ProgrammeConditionId, input => input.MapFrom(i => i.Id));

            CreateMap<ProgrammeCustomFieldDTO, ProgrammeCustomField>().ReverseMap();
            CreateMap<ProgrammeCustomField, ProgrammeCustomFieldLookup>()
                .ForMember(dest => dest.ProgrammeCustomFieldId, input => input.MapFrom(i => i.Id));

            CreateMap<VisitingFacultyAssignmentDTO, VisitingFacultyAssignment>().ReverseMap();

            CreateMap<SectionDTO, Section>().ReverseMap();
            CreateMap<AssessmentTypeDTO, AssessmentType>().ReverseMap();
            CreateMap<AssessmentType, AssessmentTypeLookup>().ForMember(dest => dest.AssessmentTypeId, input => input.MapFrom(i => i.Id));
            CreateMap<AssessmentDTO, Assessment>().ReverseMap();
            CreateMap<AssessmentResultDTO, AssessmentResult>().ReverseMap();
            CreateMap<IntakeDTO, Intake>().ReverseMap();
            CreateMap<Intake, IntakeLookup>().ForMember(dest => dest.IntakeId, input => input.MapFrom(i => i.Id));
            CreateMap<EnrollmentDTO, Enrollment>().ReverseMap();
            CreateMap<EnrollmentClassDTO, EnrollmentClass>().ReverseMap();
            CreateMap<Student, StudentLookup>().ForMember(dest => dest.StudentId, input => input.MapFrom(i => i.Id));
            CreateMap<FileStorage, FileStorageDTO>().ReverseMap();
            CreateMap<CreditTransfer, CreditTranferDTO>().ReverseMap();
            CreateMap<GradeScheme, GradeSchemeDTO>().ReverseMap();
            CreateMap<GradeEntry, GradeEntryDTO>().ReverseMap();
            CreateMap<GradeScheme, GradeSchemeLookup>().ForMember(dest => dest.GradeSchemeId, input => input.MapFrom(i => i.Id));
            CreateMap<PloType, PloTypeDTO>().ReverseMap();
            CreateMap<PloCourse, PloCourseDTO>()
                .ForMember(dest => dest.PloTypeId, opt => opt.MapFrom(src => src.PLOTypeId))
                .ReverseMap()
                .ForMember(dest => dest.PLOTypeId, opt => opt.MapFrom(src => src.PloTypeId));
            CreateMap<PloResult, PloResultDTO>().ReverseMap();
            CreateMap<PloType, PloTypeLookup>().ForMember(dest => dest.PloTypeId, input => input.MapFrom(i => i.Id));
            CreateMap<CloCourse, CloCourseDTO>().ReverseMap();
            CreateMap<CloType, CloTypeDTO>().ReverseMap();
            CreateMap<CloType, CloTypeLookup>().ForMember(dest => dest.CloTypeId, input => input.MapFrom(i => i.Id));
            CreateMap<PloProgramme, PloProgrammeDTO>().ReverseMap();
            CreateMap<FinalResult, FinalResultDTO>().ReverseMap();
            CreateMap<ResultSlipData, ResultSlipDataDTO>().ReverseMap();
            
            // Vehicle
            CreateMap<VehicleDetail, VehicleDetailDTO>().ReverseMap();
            // Add ExamType lookup mapping
            CreateMap<ExamType, ExamTypeLookup>().ForMember(dest => dest.ExamTypeId, input => input.MapFrom(i => i.Id));
            CreateMap<VehicleBooking, VehicleBookingDTO>().ReverseMap();
            CreateMap<VehicleDetail, VehicleDetailLookup>().ForMember(dest => dest.VehicleDetailId, input => input.MapFrom(i => i.Id));

            CreateMap<PublicHoliday, PublicHolidayDTO>().ReverseMap();


            // CRM tables
            CreateMap<CrmActivityDTO, CrmActivity>().ReverseMap();
            CreateMap<CrmEventDTO, CrmEvent>().ReverseMap();
            CreateMap<CrmEvent, CrmEventLookup>().ForMember(dest => dest.CrmEventId, input => input.MapFrom(i => i.Id));
            CreateMap<CrmEventCategoryDTO, CrmEventCategory>().ReverseMap();
            CreateMap<CrmEventCategory, CrmEventCategoryLookup>().ForMember(dest => dest.CrmEventCategoryId, input => input.MapFrom(i => i.Id));
            CreateMap<CrmIssueDTO, CrmIssue>().ReverseMap();
            CreateMap<CrmIssueFollowupDTO, CrmIssueFollowup>().ReverseMap();
            CreateMap<CrmIssueCommentDTO, CrmIssueComment>().ReverseMap();
            CreateMap<CrmIssueWatcherDTO, CrmIssueWatcher>().ReverseMap();

            CreateMap<CrmLeadDTO, CrmLead>().ReverseMap();
            CreateMap<CrmLead, CrmLeadLookup>()
                .ForMember(dest => dest.CrmLeadId, input => input.MapFrom(i => i.Id))
                .ForMember(dest => dest.Name, input => input.MapFrom(i => i.FormalName));

            CreateMap<CrmLeadAddressDTO, CrmLeadAddress>().ReverseMap();

            CreateMap<CrmSchoolDTO, CrmSchool>().ReverseMap();
            CreateMap<CrmSchool, CrmSchoolLookup>().ForMember(dest => dest.CrmSchoolId, input => input.MapFrom(i => i.Id));

            // App UI tables
            CreateMap<FavoriteDTO, Favorite>().ReverseMap();

            // System
            CreateMap<AppUserDTO, AppUser>().ReverseMap();
            CreateMap<AnnouncementDTO, Announcement>().ReverseMap();    

            //Tickets
            CreateMap<TktTicketDTO, TktTicket>().ReverseMap();
            CreateMap<TktFileStorageDTO, TktFileStorage>().ReverseMap();
            CreateMap<TktUpdateFileStorageDTO, TktUpdateFileStorage>().ReverseMap();
            CreateMap<TktTicketUpdateDTO, TktTicketUpdate>().ReverseMap();
            CreateMap<TktCategoryDTO, TktCategory>().ReverseMap();
            CreateMap<TktCategory, TktCategoryLookup>().ForMember(dest => dest.TktCategoryId, input => input.MapFrom(i => i.Id));

            //Finance
            CreateMap<FinDocsListDTO, FinDocsList>().ReverseMap();
            CreateMap<TktFileStorageDTO, TktFileStorage>().ReverseMap();
            CreateMap<FinDocsCategoryDTO, FinDocsCategory>().ReverseMap();
            CreateMap<FinDocsCategory, FinDocsCategoryLookup>().ForMember(dest => dest.FinDocsCategoryId, input => input.MapFrom(i => i.Id));
            // Tuition fee mapping - ignore navigation properties when mapping from DTO to Entity
            CreateMap<TuitionFee, TuitionFeeDTO>()
                .ForMember(dest => dest.ProgrammeName, opt => opt.MapFrom(src => src.Programme != null ? src.Programme.Name : null))
                .ForMember(dest => dest.ProgrammeCode, opt => opt.MapFrom(src => src.Programme != null ? src.Programme.Code : null))
                .ForMember(dest => dest.StartingSemesterName, opt => opt.MapFrom(src => src.StartingSemester != null ? src.StartingSemester.Name : null));
            CreateMap<TuitionFeeDTO, TuitionFee>()
                .ForMember(dest => dest.Programme, opt => opt.Ignore())
                .ForMember(dest => dest.StartingSemester, opt => opt.Ignore());
            CreateMap<TuitionFee, TuitionFeeLookup>().ForMember(dest => dest.TuitionFeeId, input => input.MapFrom(i => i.Id));
            // Scholarship type mapping
            CreateMap<ScholarshipType, ScholarshipTypeDTO>().ReverseMap();
            CreateMap<ScholarshipType, ScholarshipTypeLookup>().ForMember(dest => dest.ScholarshipTypeId, input => input.MapFrom(i => i.Id));

            //Attendance
            CreateMap<AttendanceScheduleDTO, AttendanceSchedule>().ReverseMap();
            CreateMap<AttendanceStudentDTO, AttendanceStudent>().ReverseMap();
            CreateMap<ClassTimetableDTO, ClassTimetable>().ReverseMap();
            CreateMap<AttendanceLetterDTO, AttendanceLetter>().ReverseMap();
            
            CreateMap<VisitorEventDTO, VisitorEvent>().ReverseMap();
            CreateMap<VisitorDetailDTO, VisitorDetail>().ReverseMap();
            
            //Room
            CreateMap<RoomDTO, Room>().ReverseMap();
            CreateMap<Room, RoomLookup>()
                .ForMember(dest => dest.RoomId, input => input.MapFrom(i => i.Id))
                .ForMember(dest => dest.MaxCapacity, input => input.MapFrom(i => i.MaxCapacity));
            CreateMap<RoomBookingDTO, RoomBooking>().ReverseMap();

            //Accommodation
            CreateMap<AccommodationDTO, Accommodation>().ReverseMap();
            CreateMap<Accommodation, AccommodationLookup>().ForMember(dest => dest.AccommodationId, input => input.MapFrom(i => i.Id));
            CreateMap<StudentAccommodationDTO, StudentAccommodation>().ReverseMap();
            CreateMap<AccommodationApplicationDTO, AccommodationApplication>().ReverseMap();

            //user
            CreateMap<UserDTO, UserLookup>().ForMember(dest => dest.LecturerId, input => input.MapFrom(i => i.Id));

            //Staff
            CreateMap<StaffDTO, Staff>().ReverseMap();
            CreateMap<Staff, StaffLookup>().ForMember(dest => dest.ManagerId, input => input.MapFrom(i => i.Id));

            // Staff blocked times
            CreateMap<CMS_DataAccess.StaffBlockedTime, StaffBlockedTimeDTO>().ReverseMap();

            //inventory
            CreateMap<InventoryDTO, Inventory>().ReverseMap();
            CreateMap<InventoryFileStorageDTO, InventoryFileStorage>().ReverseMap();
            CreateMap<InventoryRecordDTO, InventoryRecord>().ReverseMap();

            //tvet
            CreateMap<TVETStudentDTO, TVETStudent>().ReverseMap();
            CreateMap<TVETClassDTO, TVETClass>().ReverseMap();
            CreateMap<TVETCompanyDTO, TVETCompany>().ReverseMap();
            CreateMap<TVETCompany, TVETCompanyLookup>().ForMember(dest => dest.TVETCompanyId, input => input.MapFrom(i => i.Id));
            CreateMap<TVETClassScheduleDTO, TVETClassSchedule>().ReverseMap();
            CreateMap<TVETClassAttendanceDTO, TVETClassAttendance>().ReverseMap();

            // SKM DKM
            CreateMap<SKMClassDTO, SKMClass>().ReverseMap();
            CreateMap<SKMClass, SKMClassLookup>().ForMember(dest => dest.SKMClassId, input => input.MapFrom(i => i.Id));
            CreateMap<SKMStudentDTO, SKMStudent>().ReverseMap();
            CreateMap<SKMLeaveApplicationDTO, SKMLeaveApplication>().ReverseMap();
            CreateMap<SKMAttendanceSessionDTO, SKMAttendanceSession>()
                .ForMember(dest => dest.SKMAttendances, input => input.Ignore())   // never attach attendance rows from a DTO
                .ReverseMap();
            CreateMap<SKMAttendanceDTO, SKMAttendance>().ReverseMap();
            CreateMap<SKMWarningLetterDTO, SKMWarningLetter>().ReverseMap();
            CreateMap<SKMStudentQualificationDTO, SKMStudentQualification>().ReverseMap();
            CreateMap<SKMStudentSiblingDTO, SKMStudentSibling>().ReverseMap();

            // DKM
            CreateMap<DKMClassDTO, DKMClass>().ReverseMap();
            CreateMap<DKMClass, DKMClassLookup>().ForMember(dest => dest.DKMClassId, input => input.MapFrom(i => i.Id));
            CreateMap<DKMStudentDTO, DKMStudent>().ReverseMap();
            CreateMap<DKMLeaveApplicationDTO, DKMLeaveApplication>().ReverseMap();
            CreateMap<DKMAttendanceSessionDTO, DKMAttendanceSession>()
                .ForMember(dest => dest.DKMAttendances, input => input.Ignore())   // never attach attendance rows from a DTO
                .ReverseMap();
            CreateMap<DKMAttendanceDTO, DKMAttendance>().ReverseMap();
            CreateMap<DKMWarningLetterDTO, DKMWarningLetter>().ReverseMap();
            CreateMap<DKMStudentQualificationDTO, DKMStudentQualification>().ReverseMap();
            CreateMap<DKMStudentSiblingDTO, DKMStudentSibling>().ReverseMap();

            // The SKM / DKM programme list, shared by both modules
            CreateMap<SKMDKMProgrammeDTO, SKMDKMProgramme>().ReverseMap();
            CreateMap<SKMDKMProgrammeCustomFieldDTO, SKMDKMProgrammeCustomField>().ReverseMap();

            // The combined New Student form fills an SKMStudentDTO; a DKM programme's student is copied into a DKMStudentDTO
            // (SKMDKMStudentService). The form has no registration-form rows to copy.
            CreateMap<SKMStudentDTO, DKMStudentDTO>()
                .ForMember(dest => dest.DKMClassId, input => input.MapFrom(i => i.SKMClassId))
                .ForMember(dest => dest.Qualifications, input => input.Ignore())
                .ForMember(dest => dest.Siblings, input => input.Ignore());

            // NEW mappings
            CreateMap<CombinedClassGroupDTO, CombinedClassGroup>()
                .ForMember(dest => dest.Members, opt => opt.Ignore());
            CreateMap<CombinedClassGroup, CombinedClassGroupDTO>()
                .ForMember(dest => dest.ClassIds, opt => opt.MapFrom(src => src.Members.Select(m => m.ClassId)));

            CreateMap<StudentAcademic, StudentAcademicDTO>().ReverseMap(); // NEW academic mapping
            CreateMap<StudentGuardian, StudentGuardianDTO>().ReverseMap();
            CreateMap<StudentSibling, StudentSiblingDTO>().ReverseMap(); // NEW: Student Sibling mapping
            CreateMap<ExamType, ExamTypeDTO>().ReverseMap(); // NEW academic mapping
            CreateMap<SecondarySubject, SecondarySubjectDTO>().ReverseMap(); // NEW academic mapping
            CreateMap<ExamType, ExamTypeLookup>().ForMember(dest => dest.ExamTypeId, input => input.MapFrom(i => i.Id));
            CreateMap<SecondarySubject, SecondarySubjectLookup>().ForMember(dest => dest.SecondarySubjectId, input => input.MapFrom(i => i.Id));
          
            CreateMap<SSISurveyAnswer, SSISurveyAnswerDTO>().ReverseMap();
            CreateMap<SSISurveyStudent, SSISurveyStudentDTO>().ReverseMap();
            CreateMap<SSISurvey, SSISurveyDTO>().ReverseMap();
            CreateMap<SSICategory, SSICategoryDTO>().ReverseMap();
            CreateMap<SSIQuestion, SSIQuestionDTO>().ReverseMap();
            CreateMap<SSISurveyQuestion, SSISurveyQuestionDTO>().ReverseMap();
            CreateMap<StudentEmployment, StudentEmploymentDTO>().ReverseMap();

            // Training
            CreateMap<TrainingApplication, TrainingApplicationDTO>().ReverseMap();
            CreateMap<TrainingAttendance, TrainingAttendanceDTO>().ReverseMap();
            CreateMap<TrainingCourse, TrainingCourseDTO>().ReverseMap();

            // Semester Course Offered
            CreateMap<SemesterCourseOffered, SemesterCourseOfferedDTO>();
            CreateMap<SemesterCourseOfferedDTO, SemesterCourseOffered>()
                .ForMember(dest => dest.Programme, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Semester, opt => opt.Ignore());

            // Student Course Selection
            CreateMap<StudentCourseSelection, StudentCourseSelectionDTO>();
            CreateMap<StudentCourseSelectionDTO, StudentCourseSelection>()
                .ForMember(dest => dest.Student, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollment, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Semester, opt => opt.Ignore())
                .ForMember(dest => dest.Programme, opt => opt.Ignore());
            CreateMap<PaymentType, PaymentTypeDTO>().ReverseMap();
            CreateMap<PaymentType, PaymentTypeLookup>();

            // Student Semester Fee + Installments
            CreateMap<StudentSemesterFeeInstallment, StudentSemesterFeeInstallmentDTO>().ReverseMap();

            // Document Template
            CreateMap<DocumentTemplate, DocumentTemplateDTO>().ReverseMap();

            // Student Club Module
            CreateMap<ELEClubDTO, ELEClub>().ReverseMap();
            CreateMap<ELEClub, ELEClubLookup>().ForMember(dest => dest.ClubId, input => input.MapFrom(i => i.Id));
            CreateMap<ELEClubMemberDTO, ELEClubMember>().ReverseMap();
            CreateMap<ELEClubEventDTO, ELEClubEvent>().ReverseMap();
            CreateMap<ELEClubEventRegistrationDTO, ELEClubEventRegistration>().ReverseMap();
            CreateMap<ELEClubEventAttendanceDTO, ELEClubEventAttendance>().ReverseMap();
            CreateMap<ELEClubPointTransactionDTO, ELEClubPointTransaction>().ReverseMap();
            CreateMap<ELEClubPointEligibleProgrammeDTO, ELEClubPointEligibleProgramme>().ReverseMap();

            // Points Rubric System
            CreateMap<ELERubricCategoryDTO, ELERubricCategory>().ReverseMap();
            CreateMap<ELERubricGroupDTO, ELERubricGroup>().ReverseMap();
            CreateMap<ELERubricGroup, ELERubricGroupLookup>().ForMember(dest => dest.GroupId, input => input.MapFrom(i => i.Id));
            CreateMap<ELERubricAxisDTO, ELERubricAxis>().ReverseMap();
            CreateMap<ELERubricAxisValueDTO, ELERubricAxisValue>().ReverseMap();
            CreateMap<ELERubricCellDTO, ELERubricCell>().ReverseMap();
        }
    }
}
