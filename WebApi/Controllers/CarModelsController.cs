using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Dto_Common_Enteties;
using IBll_Services;
namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarModelsController : ControllerBase
    {
        IBll<CarModelDto> Bllc;

        public CarModelsController(IBll<CarModelDto> iBllc) {
            this.Bllc = iBllc;
        }

        [HttpGet]
        public async Task<List<Dto_Common_Enteties.CarModelDto>> getAsync()
        {
            //Bll_Services.CarModelsBll Bllc = new Bll_Services.CarModelsBll();
            return await Bllc.SelectAllAsync();
        }
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            //Bll_Services.CarModelsBll CarModels = new Bll_Services.CarModelsBll();
            return await Bllc.DeleteAsync(id);
        }
        [HttpPost]
        public async Task<int> PostAsync(Dto_Common_Enteties.CarModelDto u)
        {
            //Bll_Services.CarModelsBll CarModels = new Bll_Services.CarModelsBll();
            return await Bllc.AddAsync(u);
        }
        [HttpPut]
        public async Task<int> PutAsync(int id, Dto_Common_Enteties.CarModelDto u)
        {
            //Bll_Services.CarModelsBll CarModels = new Bll_Services.CarModelsBll();
            return await Bllc.UpdateAsync(id, u);
        }

        [HttpPost]
        [Route("postMany")]
        public async Task<int> PostMAnyAsync(List<Dto_Common_Enteties.CarModelDto> u)
        {
            int x = 0;
            Bll_Services.CarModelsBll CarModels = new Bll_Services.CarModelsBll();
            foreach (var item in u)
            {
                x = await CarModels.AddAsync(item);
            }
            return x;
        }




    }
}
