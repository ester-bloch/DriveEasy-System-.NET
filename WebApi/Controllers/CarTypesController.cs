using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarTypesController : ControllerBase
    {
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.CarTypeDto>> getAsync()
        {
            Bll_Services.CarTypesBll Bllc = new Bll_Services.CarTypesBll();
            return await Bllc.SelectAllAsync();
        }
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            Bll_Services.CarTypesBll CarTypes = new Bll_Services.CarTypesBll();
            return await CarTypes.DeleteAsync(id);
        }
        [HttpPost]
        public async Task<int> PostAsync(Dto_Common_Enteties.CarTypeDto u)
        {
            Bll_Services.CarTypesBll CarTypes = new Bll_Services.CarTypesBll();
            return await CarTypes.AddAsync(u);
        }
        [HttpPut]
        public async Task<int> PutAsync(int id, Dto_Common_Enteties.CarTypeDto u)
        {
            Bll_Services.CarTypesBll CarTypes = new Bll_Services.CarTypesBll();
            return await CarTypes.UpdateAsync(id, u);
        }

        [HttpPost]
        [Route("postMany")]
        public async Task<int> PostMAnyAsync(List<Dto_Common_Enteties.CarTypeDto> u)
        {
            int x = 0;
            Bll_Services.CarTypesBll CarTypes = new Bll_Services.CarTypesBll();
            foreach (var item in u)
            {
                x = await CarTypes.AddAsync(item);
            }
            return x;
        }




    }
}
