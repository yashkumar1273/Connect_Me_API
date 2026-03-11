using System.Web.Http;

public class TestController : ApiController
{
    [HttpGet]
    [Route("api/test")]
    public string Get()
    {
        return "API Working Successfully 🚀";
    }
}