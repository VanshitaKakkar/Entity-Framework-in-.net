using AutoMapper;
using EntityFrameMVC.Data;
using EntityFrameMVC.Models.DTOS;
using EntityFrameMVC.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EntityFrameMVC.Controllers;

// Base route for all student-related actions
[Route("student")]
public class StudentController : Controller
{
    // ApplicationDBContext is used to interact with the database using Entity Framework Core
    private readonly ApplicationDBContext _dbContext;

    // IMapper is AutoMapper's interface used to map
    // Entity ↔ DTO (Student ↔ StudentDTO)
    private readonly IMapper _mapper;

    // Constructor Dependency Injection
    // ASP.NET Core automatically provides DBContext and IMapper
    public StudentController(ApplicationDBContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    // GET: /student
    // Displays list of subscribed students
    [HttpGet]
    [Route("")]
    public IActionResult Index()
    {
        // LINQ Query Syntax
        // Fetch students who are subscribed
        // Sort by Name and then Email
        var studentList = from student in _dbContext.Students
                          where student.IsSubscribed
                          orderby student.Name, student.Email
                          select student;

        // LINQ Projection
        // Select only Name and Email columns from Student table
        // Anonymous type is used here
        var namesEmails = _dbContext.Students
            .Select(s => new { s.Name, s.Email })
            .ToList();

        // Print student names to console
        foreach (var student in namesEmails)
        {
            Console.WriteLine(student.Name);
        }

        // LINQ Method Syntax (same logic as above)
        studentList = _dbContext.Students
            .Where(stud => stud.IsSubscribed)
            .OrderBy(student => student.Name);

        // Iterate through filtered student list
        foreach (var stud in studentList)
        {
            Console.WriteLine(stud.Name);
        }

        // AutoMapper usage
        // Converts List<Student> → List<StudentDTO>
        // This avoids exposing entity directly to View
        List<StudentDTO> studentDtos =
            _mapper.Map<List<StudentDTO>>(studentList);

        // Ideally we should pass DTOs to the View
        // (currently entity list is being passed)
        return View(studentList);
    }

    // GET: /student/add
    // Displays Add Student form
    [HttpGet]
    [Route("add")]
    public IActionResult AddForm()
    {
        return View();
    }

    // POST: /student/add
    // Handles form submission for adding a new student
    [HttpPost]
    [Route("add")]
    public IActionResult AddStudent(Student student)
    {
        // Server-side validation check
        if (!ModelState.IsValid)
        {
            // Return the same form with validation errors
            return View("AddForm", student);
        }

        // Add student entity to database
        _dbContext.Students.Add(student);

        // Persist changes to database
        _dbContext.SaveChanges();

        // Redirect to Index action after successful insert
        return RedirectToAction("Index");
    }

    // GET: /student/update/{id}
    // Displays Update form with existing student data
    [HttpGet]
    [Route("update/{id}")]
    public IActionResult UpdateForm(int id)
    {
        // Fetch student by primary key
        Student stud = _dbContext.Students.Find(id);

        // If student not found, return 404
        if (stud == null)
            return NotFound();

        return View(stud);
    }

    // POST: /student/update
    // Handles update form submission
    [HttpPost]
    [Route("update")]
    public IActionResult UpdateStudent(Student student)
    {
        // Fetch existing student from database
        Student stud = _dbContext.Students.Find(student.StudentId);

        if (stud == null)
            return NotFound();

        // Update only required fields
        stud.Name = student.Name;
        stud.Email = student.Email;
        stud.IsSubscribed = student.IsSubscribed;
        stud.PhoneNo = student.PhoneNo;

        // Save updated data
        _dbContext.SaveChanges();

        // Redirect back to Index page
        return RedirectToAction("Index");
    }

    // GET: /student/delete/{id}
    // Deletes student record by id
    [HttpGet]
    [Route("delete/{id}")]
    public IActionResult DeleteForm(int id)
    {
        // Find student by id
        Student stud = _dbContext.Students.Find(id);

        // Remove entity from DbSet
        _dbContext.Students.Remove(stud);

        // Commit delete operation
        _dbContext.SaveChanges();

        return RedirectToAction("Index");
    }
}
