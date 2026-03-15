using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Q2.Models;
using Q2.Repositories;

namespace Q2.Pages.Employee
{
    public class ListModel : PageModel
    {
        private readonly IEmplRepository _repo;

        public ListModel(IEmplRepository repo)
        {
            _repo = repo;
        }

        public List<Department> Departments { get; set; } = new List<Department>();
        public List<Models.Employee> Employees { get; set; } = new List<Models.Employee>(); 
        public List<EmployeeSkill> Skills { get; set; } = new List<EmployeeSkill>();

        [BindProperty(SupportsGet = true)]
        public int? DepartmentId { get; set; } //2

        [BindProperty(SupportsGet = true)]
        public int? EmployeeId { get; set; } ///1

        public Models.Employee SelectedEmployee { get; set; }
        public void OnGet()
        {
            Departments = _repo.GetDepartments();
            Employees = _repo.GetEmployees(DepartmentId);
           

            

            if (EmployeeId.HasValue && EmployeeId.Value > 0) { 
                Skills = _repo.GetSkillsOfEmployee(EmployeeId.Value);
                SelectedEmployee = _repo.GetEmployeesById(EmployeeId.Value);
            }


        }
    }
}
