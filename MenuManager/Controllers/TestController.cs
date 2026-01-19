using Microsoft.AspNetCore.Mvc;
namespace MenuManager.Controllers;


[ApiController]
[Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string Get() => "Test OK";
    }
