using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs.StudentDTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        public ITIContext db { get; }
        public IMapper map { get; }
        public StudentController(ITIContext _db, IMapper _map)
        {
            db = _db;
            map = _map;
        }

        [HttpGet]
        public IActionResult GetAll(int page = 1, int pageSize = 10)
        {
            var query = db.Students.ToList();

            var totalCount = query.Count();

            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var students = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var studentsDTO = map.Map<List<GetAllStudentDTO>>(students);

            return Ok(new
            {
                TotalCount = totalCount,
                TotalPages = totalPages,
                CurrentPage = page,
                Data = studentsDTO
            });
        }

        [HttpGet("{id:int}")]
        public ActionResult getbyid(int id)
        {
            Student s = db.Students.Where(n => n.StId == id).FirstOrDefault();
            if (s == null) return NotFound();

            GetAllStudentDTO stDTO = map.Map<GetAllStudentDTO>(s);
            return Ok(stDTO);
        }

        [HttpGet("{name:alpha}")]
        public ActionResult getbyname(string name)
        {
            Student s = db.Students.Where(n => n.StFname == name).FirstOrDefault();
            if (s == null) return NotFound();

            GetAllStudentDTO stDTO = map.Map<GetAllStudentDTO>(s);

            return Ok(stDTO);
        }

        [HttpPost]
        public ActionResult add(AddStudentDTO sdto)
        {
            if (sdto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Student s = new Student()
            {
                StFname = sdto.StFname,
                StLname = sdto.StLname,
                StAddress = sdto.StAddress,
                StAge = sdto.StAge,
                DeptId = sdto.DeptId,
                StSuper = sdto.StSuper
            };

            db.Students.Add(s);
            db.SaveChanges();
            return CreatedAtAction("getbyid", new { id = s.StId }, sdto);
        }

        [HttpPut("{id}")]
        public ActionResult update(int id, EditStudentDTO s)
        {

            if (s == null) return BadRequest();
            if (id != s.StId) return BadRequest();

            if (ModelState.IsValid)
            {
                db.Entry(s).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                db.SaveChanges();

                return NoContent();
            }
            else return BadRequest(ModelState);

        }

        [HttpDelete("{id}")]
        public ActionResult delete(int id)
        {
            Student s = db.Students.FirstOrDefault(n => n.StId == id);
            if (s == null) return NotFound();
            db.Students.Remove(s);
            db.SaveChanges();
            return Ok(s);
        }
    }
}
