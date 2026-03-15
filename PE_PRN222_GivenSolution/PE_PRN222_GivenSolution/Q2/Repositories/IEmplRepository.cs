using Q2.Models;

namespace Q2.Repositories
{
    public interface IEmplRepository
    {
        public List<Department> GetDepartments();
        public List<Employee> GetEmployees(int? departmentId);
        public Employee GetEmployeesById(int employeeId);
        List<EmployeeSkill> GetSkillsOfEmployee(int employeeId);
    }
}
