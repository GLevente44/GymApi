using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlX.XDevAPI;

namespace GymApi.Controllers
{
    [Route("/memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }


        [HttpPost("assignlesson")]
        public async Task<IActionResult> AssignLesson([FromBody] NewMemberLessonDto newMemberLessonDto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).SingleOrDefaultAsync(m => m.Id == newMemberLessonDto.MemberId);

                var lesson = await _context.Lessons.FindAsync(newMemberLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Hibás member vagy lesson id" });
                }

                bool isCreated = member.Lessons.Any(l => l.Id == newMemberLessonDto.LessonId);

                if (isCreated)
                {
                    return StatusCode(409, new { message = "Ilyen lessonje már van a membernek" });
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres összevonás!" });
            }

            catch (Exception exception)
            {

                return BadRequest(exception.Message);
            }
        }
        [HttpDelete("removelesson")]
        public async Task<IActionResult> RemoveLesson([FromBody] DeleteMemberLessonDto deleteMemberLessonDto)
        {


            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == deleteMemberLessonDto.MemberId);
                var lesson = await _context.Lessons.FindAsync(deleteMemberLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Hibás member vagy lesson id" });
                }

                member.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { message = "Sikeres törlés" });
            }

            catch (Exception exception)
            {

                return BadRequest(exception.Message);
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMemberAllLessons()
        {
            try
            {
                var members = await _context.Members.Include(m => m.Lessons).Select(m => new { Members = m.Name, MemberLesson = m.Lessons }).ToListAsync();

                return Ok(members);

            }
            catch (Exception exception)
            {

                return BadRequest(exception.Message);
            }
        }

        [HttpGet("allMembersAllLessonsById")]
        public async Task<IActionResult> AllMembersAllLessonsById([FromQuery] Guid id)
        {
            try
            {

                var members = await _context.Members.
                    Select(m => new
                    {
                        m.Id,
                        m.Name,
                        MemberLesson = m.Lessons.Select(l => l.Name).ToList()
                    }
                    ).SingleOrDefaultAsync(m => m.Id == id);

                if (members is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen tag" });
                }

                return Ok(members);

            }
            catch (Exception exception)
            {

                return BadRequest(exception.Message);
            }
        }
    }
}
