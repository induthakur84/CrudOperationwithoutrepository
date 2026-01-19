using CrudOperation.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudOperation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {


        // here we can inject the applicationdbcontext in constuctor
        private readonly ApplicationDBContext _dbContext;

        public StudentController(ApplicationDBContext dbContext) // this is constuctor
        {
            _dbContext = dbContext;
        }


        //GEt  : api/Student/GetAll
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            // Fetch all Student from database

            var students = _dbContext.Students.ToList();

            // it will return 200 ok with student list
            return Ok(students);
        }

        //GEt  : api/Student/1/GetById
        [HttpGet("{id}/GetById")]
        public IActionResult GetbyId(int id)
        {

            //Find student by id
            var student = _dbContext.Students.Find(id);
            if (student == null) {
                return NotFound(); // 404
            }
            return Ok(student); //200
        }

        //Post  : api/Student/Add
        [HttpPost("Add")]
        public IActionResult Create(Student student)
        {
            _dbContext.Students.Add(student);
            _dbContext.SaveChanges();
            return Ok(student);
        }

        //Put : api/Student/2/Update

        [HttpPut("{id}/Update")]
        public  IActionResult Update(int id, Student student)
        {
            if (id == null)
                return BadRequest();
            var updateadstudent = _dbContext.Students.Find(id);
            if (updateadstudent == null)
                return NotFound();
            updateadstudent.Name = student.Name;
            updateadstudent.username = student.username;
            updateadstudent.Rollno = student.Rollno;
            updateadstudent.password = student.password;
            _dbContext.SaveChanges();
            //
            return Ok(student);
        }

        //Delete : api/Student/2/Delete
        [HttpDelete("{id}/Delete")]

        public IActionResult Delete(int id)
        {

            var student = _dbContext.Students.Find(id);
            if (student == null)
                return NotFound();
            //Remove that studetn from the dbset or datbase and then savechange
            _dbContext.Students.Remove(student);

            _dbContext.SaveChanges();
            return Ok(" Record delete successfully");
        }

    }
}

// what is access specifier?

// what is the http method?

//what is the differnce between put and patch

// what is the differnce between IActionresult and actionresult

//httpget
//httpPost
//httpPut
//httpPatch
//httpDelete
