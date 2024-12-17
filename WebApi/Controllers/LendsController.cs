using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LendsController : ControllerBase
    {
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.LendDto>> getAsync()
        {
            Bll_Services.LendsBll Bllc = new Bll_Services.LendsBll();
            return await Bllc.SelectAllAsync();
        }
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            Bll_Services.LendsBll Lends = new Bll_Services.LendsBll();
            return await Lends.DeleteAsync(id);
        }
        [HttpPost]
        public async Task<int> PostAsync(Dto_Common_Enteties.LendDto u, int carId)
        {
            Bll_Services.LendsBll Lends = new Bll_Services.LendsBll();
            //Bll_Services.CarsBll cars = new Bll_Services.CarsBll();
            //cars.UpdateIsEmptyAsync(carId, false);
            return await Lends.AddAsync(u);
        }
        [HttpPut]
        public async Task<int> PutAsync(int id, Boolean u)
        {
            Bll_Services.LendsBll Lends = new Bll_Services.LendsBll();
            return await Lends.UpdateAsync(id, u);
        }

        [HttpPost]
        [Route("postMany")]
        public async Task<int> PostMAnyAsync(List<Dto_Common_Enteties.LendDto> u)
        {
            int x = 0;
            Bll_Services.LendsBll Lends = new Bll_Services.LendsBll();
            foreach (var item in u)
            {
                x = await Lends.AddAsync(item);
            }
            return x;
        }




    }
}
