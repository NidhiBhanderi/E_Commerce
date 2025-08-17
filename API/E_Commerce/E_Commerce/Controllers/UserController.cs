using ECommerce.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IServiceManager _serviceManager {  get; set; }
        public UserController(IServiceManager serviceManager) : base()
        {
        _serviceManager = serviceManager;
        }
    }
}
