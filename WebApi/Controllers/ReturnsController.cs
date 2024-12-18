using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnsController : ControllerBase
    {
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.ReturnDto>> getAsync()
        {
            Bll_Services.ReturnsBll Bllc = new Bll_Services.ReturnsBll();
            return await Bllc.SelectAllAsync();
        }
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            Bll_Services.ReturnsBll Returns = new Bll_Services.ReturnsBll();
            return await Returns.DeleteAsync(id);
        }
        [HttpPost]
        public async Task<int> PostAsync(Dto_Common_Enteties.ReturnDto u)
        {
            Bll_Services.ReturnsBll Returns = new Bll_Services.ReturnsBll();
            return await Returns.AddAsync(u);
        }
        [HttpPut]
        public async Task<int> PutAsync(int id, Boolean u)
        {
            Bll_Services.ReturnsBll Returns = new Bll_Services.ReturnsBll();
            return await Returns.UpdateAsync(id, u);
        }

        [HttpPost]
        [Route("postMany")]
        public async Task<int> PostMAnyAsync(List<Dto_Common_Enteties.ReturnDto> u)
        {
            int x = 0;
            Bll_Services.ReturnsBll Returns = new Bll_Services.ReturnsBll();
            foreach (var item in u)
            {
                x = await Returns.AddAsync(item);
            }
            return x;
        }




    }
}
