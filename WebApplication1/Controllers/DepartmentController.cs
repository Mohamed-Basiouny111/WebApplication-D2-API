using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.DepartmentDTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        public ITIContext db { get; }
        public IMapper map { get; }
        public DepartmentController(ITIContext _db, IMapper _map)
        {
            db = _db;
            map = _map;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Department> departments = db.Departments.ToList();
            List<GetAllDepartmentDTO> deptDTOs = map.Map<List<GetAllDepartmentDTO>>(departments);

            return Ok(deptDTOs);
            // return Ok(db.Departments.ToList());
        }

        [HttpGet("{id:int}")]
        public ActionResult getbyid(int id)
        {
            Department s = db.Departments.Where(n => n.DeptId == id).FirstOrDefault();
            if (s == null) return NotFound();

            List<GetAllDepartmentDTO> deptDTOs = map.Map<List<GetAllDepartmentDTO>>(s);
            return Ok(deptDTOs);
        }



        [HttpPost]
        public ActionResult add(AddDepartmentDTO deptdto)
        {
            if (deptdto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Department d = new Department()
            {
                DeptName = deptdto.DeptName,
                DeptDesc = deptdto.DeptDesc,
                DeptLocation = deptdto.DeptLocation,
                DeptManager = deptdto.DeptManager,
                ManagerHiredate = deptdto.ManagerHiredate

            };

            db.Departments.Add(d);
            db.SaveChanges();
            return CreatedAtAction("getbyid", new { id = d.DeptId }, deptdto);
        }
        [HttpPut("{id}")]
        public ActionResult update(int id, EditDepartmentDTO editDTo)
        {

            if (editDTo == null) return BadRequest();
            if (id != editDTo.DeptId) return BadRequest();

            if (ModelState.IsValid)
            {
                db.Entry(editDTo).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                db.SaveChanges();

                return NoContent();
            }
            else return BadRequest(ModelState);

        }

        [HttpDelete("{id}")]
        public ActionResult delete(int id)
        {
            Department s = db.Departments.FirstOrDefault(n => n.DeptId == id);
            if (s == null) return NotFound();
            db.Departments.Remove(s);
            db.SaveChanges();
            return Ok(s);
        }
    }
}
