using CMS_Business.Repository.IRepository;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class GpaCgpaRecalculationService : IGpaCgpaRecalculationService
    {
        private readonly IClassRepository _classRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IEnrollmentClassRepository _enrollmentClassRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IFinalResultRepository _finalResultRepository;
        private readonly ISemesterRepository _semesterRepository;
        private readonly IResultSlipDataRepository _resultSlipDataRepository;
        private readonly IIntakeRepository _intakeRepository;

        public GpaCgpaRecalculationService(
            IClassRepository classRepository,
            ICourseRepository courseRepository,
            IEnrollmentClassRepository enrollmentClassRepository,
            IEnrollmentRepository enrollmentRepository,
            IFinalResultRepository finalResultRepository,
            ISemesterRepository semesterRepository,
            IResultSlipDataRepository resultSlipDataRepository,
            IIntakeRepository intakeRepository)
        {
            _classRepository = classRepository;
            _courseRepository = courseRepository;
            _enrollmentClassRepository = enrollmentClassRepository;
            _enrollmentRepository = enrollmentRepository;
            _finalResultRepository = finalResultRepository;
            _semesterRepository = semesterRepository;
            _resultSlipDataRepository = resultSlipDataRepository;
            _intakeRepository = intakeRepository;
        }

        public async Task RecalculateForClassAsync(int classId)
        {
            var classData = await _classRepository.Get(classId);
            if (classData == null) return;

            int semesterId = classData.SemesterId;

            // Get all students enrolled in this class
            var enrolledStudents = await _enrollmentClassRepository.GetAllEnrollmentByClassId(classId);
            if (enrolledStudents == null || !enrolledStudents.Any()) return;

            var allClasses = await _classRepository.GetAll();

            foreach (var enrolled in enrolledStudents)
            {
                try
                {
                    await RecalculateStudentSemesterAsync(enrolled.StudentId, semesterId, allClasses);
                }
                catch
                {
                    // Log but don't block other students
                    continue;
                }
            }
        }

        private async Task RecalculateStudentSemesterAsync(int studentId, int semesterId, IEnumerable<ClassDTO> allClasses)
        {
            // Find the enrollment for this student
            var enrollment = await _enrollmentRepository.GetLatestEnrollmentByStudentID(studentId);
            if (enrollment == null || enrollment.Id == 0) return;

            int enrollmentId = enrollment.Id;

            // Determine MPU exclusion (intake 2601+)
            bool excludeMpu = false;
            if (enrollment.IntakeId.HasValue)
            {
                var allIntakes = await _intakeRepository.GetLookup();
                if (allIntakes != null && allIntakes.Any())
                {
                    var jan2026Intake = allIntakes.FirstOrDefault(i =>
                    {
                        var name = (i.Name ?? "").ToUpperInvariant().Replace(" ", "");
                        var code = (i.Code ?? "").ToUpperInvariant().Replace(" ", "");
                        return name.Contains("JAN2026") || name.Contains("JANUARY2026")
                            || code.Contains("JAN2026") || code.Contains("JANUARY2026")
                            || code == "2601";
                    });

                    if (jan2026Intake != null && enrollment.IntakeId.Value >= jan2026Intake.IntakeId)
                    {
                        excludeMpu = true;
                    }
                }
            }

            // Get semester sequence for this student
            var semesterSeq = await _semesterRepository.GetSemesterWithSeqLatest(studentId, enrollmentId);
            if (semesterSeq == null || !semesterSeq.Any()) return;

            var currentSemSeq = semesterSeq.FirstOrDefault(s => s.Id == semesterId);
            if (currentSemSeq == null) return;

            int semCount = currentSemSeq.SequenceNumber;

            // Get current semester enrollment data
            var enrollmentClassData = await _enrollmentClassRepository.GetStudentResultBySemv2(studentId, semesterId);

            if (excludeMpu)
            {
                foreach (var item in enrollmentClassData)
                {
                    if (IsMpuCourse(item.Code))
                    {
                        item.CreditHour = 0;
                        item.GradePointObtain = 0;
                        item.GPxCH = 0;
                    }
                }
            }

            if (!enrollmentClassData.Any()) return;

            // Determine previous semester
            var previousSemester = semesterSeq
                .OrderBy(s => s.SequenceNumber)
                .FirstOrDefault(s => s.SequenceNumber == semCount - 1);

            var hasIndustrial = enrollmentClassData.Any(e => e.CourseName == "Industrial Training");
            var nonIndustrialCourses = enrollmentClassData.Where(e => e.CourseName != "Industrial Training").ToList();
            var hasOtherCourses = nonIndustrialCourses.Any();

            double finalGPA;
            double finalCGPA;

            // Check if industrial completed previously
            bool industrialCompletedPreviously = false;
            IEnumerable<FinalResultDTO> previousCumulative = Enumerable.Empty<FinalResultDTO>();
            if (previousSemester != null)
            {
                previousCumulative = await _finalResultRepository.GetStudentResultByCumulativeSemesterFinalResut(studentId, enrollmentId, previousSemester.Id)
                    ?? Enumerable.Empty<FinalResultDTO>();
                industrialCompletedPreviously = previousCumulative.Any(r => r.CourseName == "Industrial Training");
            }

            if (hasIndustrial && !hasOtherCourses && industrialCompletedPreviously)
            {
                var prevAcademic = previousCumulative.Where(r => r.CourseName != "Industrial Training").ToList();
                if (excludeMpu) prevAcademic = prevAcademic.Where(r => !IsMpuCourse(r.CourseCode)).ToList();

                finalGPA = 2.00;
                int cumulativeCH = prevAcademic.Sum(x => x.CreditHour);
                double cumulativeGPxCH = prevAcademic.Sum(x => x.GPxCH);
                finalCGPA = cumulativeCH == 0 ? 0 : Math.Round(cumulativeGPxCH / cumulativeCH, 2, MidpointRounding.AwayFromZero);
            }
            else if (hasIndustrial && !hasOtherCourses)
            {
                int cumulativeSemesterId = previousSemester?.Id ?? semesterId;
                var cumulativeFinals = await _finalResultRepository.GetStudentResultByCumulativeSemesterFinalResut(studentId, enrollmentId, cumulativeSemesterId);
                var bestFinals = PickBestAttempts(cumulativeFinals, semesterId, allClasses).ToList();
                if (excludeMpu) bestFinals = bestFinals.Where(r => !IsMpuCourse(r.CourseCode)).ToList();

                double cgpa = bestFinals.Sum(x => x.GPxCH);
                int totalAllCH = bestFinals.Sum(x => x.CreditHour);

                finalGPA = 2.00;
                finalCGPA = totalAllCH == 0 ? 0 : Math.Round(cgpa / totalAllCH, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                // Normal or mixed semester
                bool priorIndustrialOnly = await DetectPriorIndustrialOnlySemesterAsync(studentId, semesterSeq, semCount, enrollmentId);

                var calculationSet = hasIndustrial ? nonIndustrialCourses : enrollmentClassData.ToList();
                if (excludeMpu) calculationSet = calculationSet.Where(e => !IsMpuCourse(e.Code)).ToList();

                double gpa = Math.Round(calculationSet.Sum(x => x.GPxCH), 2);
                int totalCH = calculationSet.Sum(x => x.CreditHour);

                var cumulativeFinals = await _finalResultRepository.GetStudentResultByCumulativeSemesterFinalResut(studentId, enrollmentId, semesterId);

                if (hasIndustrial || priorIndustrialOnly)
                {
                    cumulativeFinals = cumulativeFinals.Where(x => x.CourseName != "Industrial Training").ToList();
                }

                var bestFinals = PickBestAttempts(cumulativeFinals, semesterId, allClasses).ToList();
                if (excludeMpu) bestFinals = bestFinals.Where(r => !IsMpuCourse(r.CourseCode)).ToList();

                double cgpa = bestFinals.Sum(x => x.GPxCH);
                int totalAllCH = bestFinals.Sum(x => x.CreditHour);

                finalGPA = totalCH == 0 ? 0 : Math.Round(gpa / totalCH, 2, MidpointRounding.AwayFromZero);
                finalCGPA = totalAllCH == 0 ? 0 : Math.Round(cgpa / totalAllCH, 2, MidpointRounding.AwayFromZero);
            }

            // Persist to ResultSlipData
            var resultSlip = await _resultSlipDataRepository.Get(studentId, semesterId);
            if (resultSlip == null || resultSlip.Id == 0)
            {
                var newRecord = new ResultSlipDataDTO
                {
                    StudentId = studentId,
                    SemesterId = semesterId,
                    GPA = finalGPA,
                    CGPA = finalCGPA
                };
                await _resultSlipDataRepository.Create(newRecord);
            }
            else
            {
                resultSlip.GPA = finalGPA;
                resultSlip.CGPA = finalCGPA;
                await _resultSlipDataRepository.Update(resultSlip);
            }
        }

        private async Task<bool> DetectPriorIndustrialOnlySemesterAsync(int studentId, IEnumerable<SemesterDTO> semesterSeq, int currentSequence, int enrollmentId)
        {
            foreach (var sem in semesterSeq.Where(s => s.SequenceNumber < currentSequence))
            {
                var semData = await _enrollmentClassRepository.GetStudentResultBySemv2(studentId, sem.Id);
                if (semData.Any() && semData.All(c => c.CourseName == "Industrial Training"))
                {
                    return true;
                }
            }
            return false;
        }

        private static IEnumerable<FinalResultDTO> PickBestAttempts(IEnumerable<FinalResultDTO> finals, int currentSemId, IEnumerable<ClassDTO> allClasses)
        {
            if (finals == null) return Enumerable.Empty<FinalResultDTO>();

            return finals
                .GroupBy(r => r.CourseId)
                .Select(g =>
                {
                    if (g.Count() == 1) return g.First();

                    if (g.All(x => x.IsRetake))
                    {
                        var current = g.FirstOrDefault(x =>
                            allClasses?.FirstOrDefault(c => c.Id == x.ClassId)?.SemesterId == currentSemId);
                        if (current != null) return current;
                    }

                    return g
                        .OrderByDescending(x => x.GradePoint)
                        .ThenByDescending(x => x.GPxCH)
                        .ThenByDescending(x => x.ClassId)
                        .First();
                });
        }

        private static bool IsMpuCourse(string courseCode)
            => !string.IsNullOrWhiteSpace(courseCode) && courseCode.Trim().StartsWith("MPU", StringComparison.OrdinalIgnoreCase);
    }
}