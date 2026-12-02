using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace GymApi.Controllers
{
    [Route("/lessons")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly GymdbContext _context;
        public LessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto newLessonDto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLessonDto.Name,
                    RegTime = DateTime.Now
                };

                if (lesson is not null)
                {
                    await _context.Lessons.AddAsync(lesson);
                    await _context.SaveChangesAsync();

                    return StatusCode(201, new { message = "Felvéve", result = lesson});

                }

                return StatusCode(400, new { message = "Hiba", result = lesson });

            }
            catch (Exception exception)
            {

                return BadRequest(exception.Message);
            }

        }

        [HttpGet("getAllLesson")]
        public async Task<IActionResult> GetAllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                if (lessons is not null)
                {
                    return StatusCode(200, new { message = "Lekérdezve", result = lessons });

                }
                return StatusCode(404, new { message = "Hiba", result = lessons });

            }
            catch (Exception exception)
            {

                return BadRequest(exception.Message);
            }

        }

        [HttpGet("byId")]
        public async Task<IActionResult> GetLessonById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.SingleOrDefaultAsync(l => l.Id == id);

                if (lesson is not null)
                {
                    return StatusCode(200, new { message = "Lekérdezve", result = lesson });

                }
                return StatusCode(404, new { message = "Hiba", result = lesson });

            }
            catch (Exception exception)
            {

                return BadRequest(exception.Message);
            }

        }






    }
}
