namespace WebApplication1.DTOs.DepartmentDTOs
{
    public class GetAllDepartmentDTO
    {
        public int DeptId { get; set; }

        public string DeptName { get; set; }

        public string DeptDesc { get; set; }

        public string DeptLocation { get; set; }

        public int StudentCount { get; set; }

        public DateOnly? ManagerHiredate { get; set; }

    }
}
