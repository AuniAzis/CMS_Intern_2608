using Syncfusion.Blazor;
using CMS_Business.Repository.IRepository;
using CMS_Models;
using Syncfusion.Blazor.Data;


/// THIS CLASS IS NO LONGER USED!

/// Adapted from https://www.syncfusion.com/blogs/post/build-blazor-crud-application-with-dapper.aspx
/// Sample code in github: https://github.com/SyncfusionExamples/blazor-datagrid-dapper-crud/tree/main/NET6/Dapper.CRUD
///    Downloaded and saved in D:\repo\blazor-datagrid-dapper-crud-main\NET6\Dapper.CRUD
namespace CMSWeb_Server
{
    public class StudentDataAdaptor : DataAdaptor
    {
        private IStudentRepository _studentRepository;
        public StudentDataAdaptor(IStudentRepository repository)
        {
            _studentRepository = repository;
        }

        public override async Task<object> ReadAsync(DataManagerRequest dm, string key = null)
        {
            IEnumerable<StudentDTO> DataSource = await _studentRepository.GetPageData(dm.Skip, dm.Take); //.GetAll(); 
            int count = await _studentRepository.GetCount();

            if (dm.Search != null && dm.Search.Count > 0)
            {
                // Searching
                DataSource = DataOperations.PerformSearching(DataSource, dm.Search);
            }
            if (dm.Sorted != null && dm.Sorted.Count > 0)
            {
                // Sorting
                DataSource = DataOperations.PerformSorting(DataSource, dm.Sorted);
            }
            if (dm.Where != null && dm.Where.Count > 0)
            {
                // Filtering
                DataSource = DataOperations.PerformFiltering(DataSource, dm.Where, dm.Where[0].Operator);
            }
            //int count = DataSource.Cast<StudentDTO>().Count();
            //if (dm.Skip != 0)
            //{
            //    //Paging
            //    DataSource = DataOperations.PerformSkip(DataSource, dm.Skip);
            //}
            //if (dm.Take != 0)
            //{
            //    DataSource = DataOperations.PerformTake(DataSource, dm.Take);
            //}
            return dm.RequiresCounts ? new DataResult() { Result = DataSource, Count = count } : count;
        }

        public override async Task<object> InsertAsync(DataManager dm, object data, string key)
        {
            await _studentRepository.Create(data as StudentDTO);
            return data;
        }

        public override async Task<object> UpdateAsync(DataManager dm, object data, string keyField, string key)
        {
            await _studentRepository.Update(data as StudentDTO);
            return data;
        }

        public override async Task<object> RemoveAsync(DataManager dm, object primaryKeyValue, string keyField, string key)
        {
            await _studentRepository.Delete(Convert.ToInt32(primaryKeyValue));
            return primaryKeyValue;
        }
    }
}

//public class CustomAdaptor : DataAdaptor
//{
//    // Performs data Read operation
//    public override object Read(DataManagerRequest dm, string key = null)
//    {
//        IEnumerable<StudentDTO> DataSource = new IEnumerable<StudentDTO>(); //Students_Custom;
//        if (dm.Search != null && dm.Search.Count > 0)
//        {
//            // Searching
//            DataSource = DataOperations.PerformSearching(DataSource, dm.Search);
//        }
//        if (dm.Sorted != null && dm.Sorted.Count > 0)
//        {
//            // Sorting
//            DataSource = DataOperations.PerformSorting(DataSource, dm.Sorted);
//        }
//        if (dm.Where != null && dm.Where.Count > 0)
//        {
//            // Filtering
//            DataSource = DataOperations.PerformFiltering(DataSource, dm.Where, dm.Where[0].Operator);
//        }
//        int count = DataSource.Cast<StudentDTO>().Count();
//        if (dm.Skip != 0)
//        {
//            //Paging
//            DataSource = DataOperations.PerformSkip(DataSource, dm.Skip);
//        }
//        if (dm.Take != 0)
//        {
//            DataSource = DataOperations.PerformTake(DataSource, dm.Take);
//        }
//        DataResult DataObject = new DataResult();
//        if (dm.Aggregates != null) // Aggregation
//        {
//            DataObject.Result = DataSource;
//            DataObject.Count = count;
//            DataObject.Aggregates = DataUtil.PerformAggregation(DataSource, dm.Aggregates);

//            return dm.RequiresCounts ? DataObject : (object)DataSource;
//        }
//        return dm.RequiresCounts ? new DataResult() { Result = DataSource, Count = count } : (object)DataSource;
//    }
//
