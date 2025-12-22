using Back.models.studentDTO;

namespace Back.Interfaces
{
    public interface IStudentBL
    {
        List<StudentDTO> GetStudents();
        StudentDTO AddStudent(StudentDTO dto);
    }
}
