using CMS_Business.Repository.IRepository;
using CMS_Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitorContoller : ControllerBase
    {
        private readonly IVisitorEventRepository _visitorEventRepository;
        private readonly IVisitorDetailRepository _visitorDetailRepository;

        public VisitorContoller(IVisitorEventRepository _visitorEventRepository, IVisitorDetailRepository _visitorDetailRepository)
        {
            this._visitorEventRepository = _visitorEventRepository;
            this._visitorDetailRepository = _visitorDetailRepository;
        }

        //[HttpPost]
        //public Task<ActionResult<VisitorEventDTO>> PostItem(VisitorEventDTO visitorEventDTO)
        //{
        //    try
        //    {

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
    }
}
