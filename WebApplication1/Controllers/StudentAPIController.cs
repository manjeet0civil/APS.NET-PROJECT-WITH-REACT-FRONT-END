using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {

        private readonly ManjeetDbContext context;
		public StudentAPIController(ManjeetDbContext context)
        {
            this.context = context;

		}

        [HttpGet]
        public async Task<ActionResult<List<DetailList>>> GetAllStudents()
        {
            var students = await context.DetailLists.ToListAsync();
            return Ok(students);
		}


		

		[HttpGet("{id}")]
		public async Task<ActionResult<DetailList>> GetStudentsById(int id)
		{
			var data = await context.DetailLists.FindAsync(id);

			if (data == null)
				return NotFound();

			return Ok(data);
		}


		[HttpPost]
		public async Task<ActionResult<List<DetailList>>> PostStudents(DetailList detail)
		{
			await context.DetailLists.AddAsync(detail);
			await context.SaveChangesAsync();

			return Ok(detail);

		}


		[HttpPut("{id}")]
		public async Task<ActionResult<List<DetailList>>> UpdateStudents(int id, DetailList detail)
		{
			if(id != detail.SNo)
			{
				return BadRequest();
			}
			context.Entry(detail).State = EntityState.Modified;
			await context.SaveChangesAsync();
			return Ok(detail);

		}


		[HttpDelete("{id}")]
		public async Task<ActionResult<List<DetailList>>> DeleteStudents(int id)
		{
			var std=await context.DetailLists.FindAsync(id);
			if (std == null)
			{
				return NotFound();
			}

			context.DetailLists.Remove(std);
			await context.SaveChangesAsync();
			return Ok();

		}


	}
}
