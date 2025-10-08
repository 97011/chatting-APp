using API.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace API.Controllers
{
    [ServiceFilter(typeof(LogUserActivity))]
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {

    }
    //making this file as common calling where every. it is necessary it acts as template
}