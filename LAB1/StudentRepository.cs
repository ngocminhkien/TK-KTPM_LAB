using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudentManagement
{
    public class StudentRepository
    {
        private readonly List<Student> _students = new();
        private int _nextId = 1;
        private readonly string _filePath;

        public StudentRepository(string filePath)
        {
            _filePath = filePath;
            Load();
        }

        public IReadOnlyList<Student> GetAll()
        {
            return _students.AsReadOnly();
        }

        public void Add(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
            Save();
        }

        public void Update(Student student)
        {
            var index = _students.FindIndex(item => item.Id == student.Id);
            if (index < 0)
            {
                return;
            }

            _students[index] = student;
            Save();
        }

        public bool Delete(int id)
        {
            var student = _students.FirstOrDefault(item => item.Id == id);
            if (student == null)
            {
                return false;
            }

            _students.Remove(student);
            Save();
            return true;
        }

        private void Load()
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            var lines = File.ReadAllLines(_filePath);
            foreach (var line in lines)
            {
                try
                {
                    var student = Student.FromFileString(line);
                    _students.Add(student);
                }
                catch
                {
                    // Bỏ qua dòng không hợp lệ để đảm bảo ứng dụng vẫn chạy.
                }
            }

            if (_students.Any())
            {
                _nextId = _students.Max(item => item.Id) + 1;
            }
        }

        private void Save()
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllLines(_filePath, _students.Select(item => item.ToFileString()));
        }
    }
}
