using IBll_Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        IcarsBll Bllc;
        public CarsController(IcarsBll c) { Bllc=c;}
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.CarDto>> getAsync()
        {
            return await Bllc.SelectAllAsync();

        }
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            return await Bllc.DeleteAsync(id);
        }
        [HttpPost]
        public async Task<int> PostAsync( Dto_Common_Enteties.CarDto u)
        {
            return await Bllc.AddAsync( u);
        }
        [HttpPut]
        public async Task<int> PutAsync(int id, Dto_Common_Enteties.CarDto u)
        {
            return await Bllc.UpdateAsync(id, u);
        }

        [HttpPut]
        [Route("IsEmpty")]
        public async Task<int> ChangeIsEmptyAsync(int id,bool empty)
        {
            return await Bllc.UpdateIsEmptyAsync(id,empty);
        }

        [HttpPost]
        [Route("postMany")]
        public async Task<int> PostManyAsync( List <Dto_Common_Enteties.CarDto> u)
        { int x=0;
            foreach (var item in u)
            {
               x= await Bllc.AddAsync(item);
            }
            return x;
        }
        



    }
}
