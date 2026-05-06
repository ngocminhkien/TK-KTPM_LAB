using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
{
    public class StudentService
    {
        private readonly StudentRepository _repository;

        public StudentService(StudentRepository repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<Student> GetAll()
        {
            return _repository.GetAll();
        }

        public Student? GetById(int id)
        {
            return _repository.GetAll().FirstOrDefault(student => student.Id == id);
        }

        public void AddStudent(string name, string email, string address, int age, string grade)
        {
            var student = new Student
            {
                Name = name,
                Email = email,
                Address = address,
                Age = age,
                Grade = grade
            };

            _repository.Add(student);
        }

        public bool UpdateStudent(int id, string name, string email, string address, int age, string grade)
        {
            var current = GetById(id);
            if (current == null)
            {
                return false;
            }

            current.Name = name;
            current.Email = email;
            current.Address = address;
            current.Age = age;
            current.Grade = grade;

            _repository.Update(current);
            return true;
        }

        public bool DeleteStudent(int id)
        {
            return _repository.Delete(id);
        }

        public IReadOnlyList<Student> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return _repository.GetAll();
            }

            var normalized = query.Trim().ToLowerInvariant();
            var students = _repository.GetAll();
            var matches = new List<Student>();

            if (int.TryParse(normalized, out var id))
            {
                matches.AddRange(students.Where(student => student.Id == id));
            }

            matches.AddRange(students.Where(student =>
                student.Name.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                student.Address.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                student.Grade.Contains(normalized, StringComparison.OrdinalIgnoreCase)));

            return matches.Distinct().ToList();
        }
    }
}
