using AutoMapper;
using Back.Interfaces;
using Back.models.DBModels;
using Back.models.studentDTO;
using System.Text.Json;

namespace Back.Services
{
    public class StudentBL : IStudentBL
    {
        private static readonly object _lock = new();
        private readonly IMapper _mapper;
        private readonly string _filePath;

        public StudentBL(IMapper mapper, IWebHostEnvironment env)
        {
            _mapper = mapper;

            var dir = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dir);

            _filePath = Path.Combine(dir, "students.json");
        }

        public List<StudentDTO> GetStudents()
        {
            var students = Load();
            return students.Select(s => _mapper.Map<StudentDTO>(s)).ToList();
        }

        public StudentDTO AddStudent(StudentDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) || dto.FullName.Trim().Length < 3)
                throw new ArgumentException("FullName must be at least 3 characters.");

            if (string.IsNullOrWhiteSpace(dto.Phone))
                throw new ArgumentException("Phone is required.");

            var students = Load();

            var entity = _mapper.Map<Student>(dto);
            entity.Id = Guid.NewGuid().ToString();
            entity.CreatedAt = DateTime.UtcNow;

            students.Add(entity);
            Save(students);

            return _mapper.Map<StudentDTO>(entity);
        }

        private List<Student> Load()
        {
            lock (_lock)
            {
                if (!File.Exists(_filePath))
                    return new List<Student>();

                var json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Student>();

                return JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            }
        }

        private void Save(List<Student> students)
        {
            lock (_lock)
            {
                var json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
        }
    }
}