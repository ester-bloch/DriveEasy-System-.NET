using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.CarDto>> getAsync()
        {
            Bll_Services.CarsBll Bllc = new Bll_Services.CarsBll();
            return await Bllc.SelectAllAsync();

        }
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            Bll_Services.CarsBll cars = new Bll_Services.CarsBll();
            return await cars.DeleteAsync(id);
        }
        [HttpPost]
        public async Task<int> PostAsync( Dto_Common_Enteties.CarDto u)
        {
            Bll_Services.CarsBll cars = new Bll_Services.CarsBll();
            return await cars.AddAsync( u);
        }
        [HttpPut]
        public async Task<int> PutAsync(int id, Dto_Common_Enteties.CarDto u)
        {
            Bll_Services.CarsBll cars = new Bll_Services.CarsBll();
            return await cars.UpdateAsync(id, u);
        }

        [HttpPut]
        [Route("IsEmpty")]
        public async Task<int> ChangeIsEmptyAsync(int id,bool empty)
        {
            Bll_Services.CarsBll cars = new Bll_Services.CarsBll();
            return await cars.UpdateIsEmptyAsync(id,empty);
        }

        [HttpPost]
        [Route("postMany")]
        public async Task<int> PostManyAsync( List <Dto_Common_Enteties.CarDto> u)
        { int x=0;
            Bll_Services.CarsBll cars = new Bll_Services.CarsBll();
            foreach (var item in u)
            {
               x= await cars.AddAsync(item);
            }
            return x;
        }
        



    }
}
