using BugTrackerAPI.Models;
using BugTrackerAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BugTrackerAPI.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class BugController : ControllerBase
        {
            private readonly IBugService _service;

            public BugController(IBugService service)
            {
                _service = service;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                return Ok(await _service.GetAll());
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> Get(int id)
            {
                var bug = await _service.GetById(id);
                if (bug == null) return NotFound();
                return Ok(bug);
            }

            [HttpPost]
            public async Task<IActionResult> Create(Bug bug)
            {
                var result = await _service.Create(bug);
                return Ok(result);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, Bug bug)
            {
                var result = await _service.Update(id, bug);
                if (result == null) return NotFound();
                return Ok(result);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var result = await _service.Delete(id);
                if (!result) return NotFound();
                return NoContent();
            }
        }
    
}
