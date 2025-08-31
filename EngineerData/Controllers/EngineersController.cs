using EngineerData.Data;
using EngineerData.Models;
using EngineerData.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EngineerData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngineersController : ControllerBase
    {
        public readonly ApplicationDbContext dbContext;
        public EngineersController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [HttpGet]
        public IActionResult GetAllEngineers()
        {
            var allEngineers = dbContext.Engineers.ToList();
            return Ok(allEngineers);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEngineerById(Guid id)
        {
            var employee = dbContext.Engineers.Find(id);
            if (employee is null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEngineer(AddEngineerDto addEngineerDto)
        {
            var engineerEntity = new Engineer()
            {
                Name = addEngineerDto.Name,
                Email = addEngineerDto.Email,
                Phone = addEngineerDto?.Phone,
                Salary = addEngineerDto.Salary
            };
            dbContext.Engineers.Add(engineerEntity);
            dbContext.SaveChanges();
            return Ok(engineerEntity);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEngineer(Guid id, UpdateEngineerDto updateEngineerDto)
        {
            var employee = dbContext.Engineers.Find(id);
            if(employee is null)
            {
                return NotFound();
            }
            employee.Name = updateEngineerDto.Name;
            employee.Email = updateEngineerDto.Email;
            employee.Phone = updateEngineerDto.Phone;
            employee.Salary = updateEngineerDto.Salary;

            dbContext.SaveChanges();

            return Ok(employee);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEngineer(Guid id)
        {
            var employee = dbContext.Engineers.Find(id);
            if(employee is null)
            {
                return NotFound();
            }
            dbContext.Engineers.Remove(employee);

            dbContext.SaveChanges();
            return Ok(employee);
        }
        [HttpPatch]
        [Route("{id:guid}")]
        public IActionResult PatchEngineer(Guid id, PatchEngineerDto patchEngineerDto)
        {
            var employee = dbContext.Engineers.Find(id);
            if(employee is null)
            {
                return NotFound();
            }
            employee.Name = patchEngineerDto.Name;
            employee.Email = patchEngineerDto.Email;
            employee.Phone = patchEngineerDto.Phone;
            employee.Salary = patchEngineerDto.Salary;
            dbContext.SaveChanges();

        }
    }
}
