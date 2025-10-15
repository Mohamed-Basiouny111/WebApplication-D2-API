using AutoMapper;
using WebApplication1.DTOs.DepartmentDTOs;
using WebApplication1.DTOs.StudentDTOs;
using WebApplication1.Models;

namespace WebApplication1.MapperConfig
{
    public class mappconfig : Profile
    {
        public mappconfig()
        {
            CreateMap<Department, GetAllDepartmentDTO>().AfterMap((src, dest) =>
            {
                dest.StudentCount = src.Students.Count;
            }).ReverseMap();

            CreateMap<Department, AddDepartmentDTO>().ReverseMap();
            CreateMap<Department, EditDepartmentDTO>().ReverseMap();

            CreateMap<Student, GetAllStudentDTO>().AfterMap((src, dest) =>
            {
                dest.DeptName = src.Dept?.DeptName;
                dest.supervisor = src.StSuperNavigation?.StFname;
            }).ReverseMap();

            CreateMap<Student, AddStudentDTO>().ReverseMap();
            CreateMap<Student, EditStudentDTO>().ReverseMap();

        }
    }
}
