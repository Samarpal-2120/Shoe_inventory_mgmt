using Microsoft.AspNetCore.Mvc;

namespace Shoes_Inventory_Management.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        public int DefaultPageSize { get; set; } = 3;
        public int DefaultCurrentPage { get; set; } = 1;
    }
}
