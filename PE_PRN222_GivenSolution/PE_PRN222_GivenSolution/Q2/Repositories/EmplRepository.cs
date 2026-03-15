using Microsoft.EntityFrameworkCore;
using Q2.Models;

namespace Q2.Repositories
{
    public class EmplRepository : IEmplRepository
    {
        private readonly PePrnSum25B5WaContext _context;

        public EmplRepository(PePrnSum25B5WaContext context)
        {
            _context = context;
        }

        public List<Department> GetDepartments()
        {
            return _context.Departments
                .OrderBy(d => d.DepartmentName)
                .ToList();
        }

        public List<Employee> GetEmployees(int? departmentId)
        {
            IQueryable<Employee> query = _context.Employees
                .Include(e => e.Department);

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            return query
                .OrderBy(e => e.EmployeeId)
                .ToList();
        }

        public List<EmployeeSkill> GetSkillsOfEmployee(int employeeId)
        {
            return _context.EmployeeSkills
                .Include(es => es.Skill)
                .Where(es => es.EmployeeId == employeeId)
                .OrderBy(es => es.SkillId)
                .ToList();
                
        }

        public Employee GetEmployeesById(int employeeId)
        {
            return _context.Employees.Include(e => e.Department)
                .FirstOrDefault(e => e.EmployeeId == employeeId);
        }
    }

}
