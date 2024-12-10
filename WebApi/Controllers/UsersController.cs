using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public async Task<List<Dto_Common_Enteties.UserDto>> getAsync()
        {
            Bll_Services.UsersBll BllU = new Bll_Services.UsersBll();
            return await BllU.SelectAllAsync();

        }
        [HttpGet("{name}/{Password}")]

        public async Task<Dto_Common_Enteties.UserDto> getOneAsync(string name, string Password)
        {
            Bll_Services.UsersBll BllU = new Bll_Services.UsersBll();
            return await BllU.SelectOneAsync(name, Password);

        }
        //[HttpGet]
        //[Route("name{name},address={Password}")]

        //public async Task<Dto_Common_Enteties.UserDto> getOneAsync2(string name, string Password)
        //{
        //    Bll_Services.UsersBll BllU = new Bll_Services.UsersBll();
        //    return await BllU.SelectOneAsync(name, int.Parse(Password));
        //}
        [HttpDelete]
        public async Task<int> deleteAsync(int id)
        {
            Bll_Services.UsersBll users = new Bll_Services.UsersBll();
            return await users.DeleteAsync(id);
        }
        [HttpPut]

        public async Task<int> PutAsync(int id, Dto_Common_Enteties.UserDto u)
        {
            Bll_Services.UsersBll users = new Bll_Services.UsersBll();
            return await users.UpdateAsync(id, u);
        }
        [HttpPost]

        public async Task<int> PostAsync( Dto_Common_Enteties.UserDto u)
        {
            Bll_Services.UsersBll users = new Bll_Services.UsersBll();
            return await users.AddAsync(u);
        }



    }
}
