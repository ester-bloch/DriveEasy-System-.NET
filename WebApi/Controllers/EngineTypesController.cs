using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngineTypesController : ControllerBase
    {
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.EngineTypeDto>> getAsync()
        {
            Bll_Services.EngineTypesBll Bllc = new Bll_Services.EngineTypesBll();
            return await Bllc.SelectAllAsync();
        }
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            Bll_Services.EngineTypesBll EngineTypes = new Bll_Services.EngineTypesBll();
            return await EngineTypes.DeleteAsync(id);
        }
        [HttpPost]
        public async Task<int> PostAsync(Dto_Common_Enteties.EngineTypeDto u)
        {
            Bll_Services.EngineTypesBll EngineTypes = new Bll_Services.EngineTypesBll();
            return await EngineTypes.AddAsync(u);
        }
        [HttpPut]
        public async Task<int> PutAsync(int id, Dto_Common_Enteties.EngineTypeDto u)
        {
            Bll_Services.EngineTypesBll EngineTypes = new Bll_Services.EngineTypesBll();
            return await EngineTypes.UpdateAsync(id, u);
        }

        [HttpPost]
        [Route("postMany")]
        public async Task<int> PostMAnyAsync(List<Dto_Common_Enteties.EngineTypeDto> u)
        {
            int x = 0;
            Bll_Services.EngineTypesBll EngineTypes = new Bll_Services.EngineTypesBll();
            foreach (var item in u)
            {
                x = await EngineTypes.AddAsync(item);
            }
            return x;
        }




    }
}
