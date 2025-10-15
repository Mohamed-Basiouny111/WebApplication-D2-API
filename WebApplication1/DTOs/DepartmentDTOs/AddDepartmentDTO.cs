namespace WebApplication1.DTOs.DepartmentDTOs
{
    public class AddDepartmentDTO
    {

        public string DeptName { get; set; }

        public string DeptDesc { get; set; }

        public string DeptLocation { get; set; }

        public int? DeptManager { get; set; }

        public DateOnly? ManagerHiredate { get; set; }
    }
}
