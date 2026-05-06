using System;

namespace StudentManagement
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Grade { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"ID: {Id}\nTên: {Name}\nEmail: {Email}\nĐịa chỉ: {Address}\nTuổi: {Age}\nLớp: {Grade}\n";
        }

        public string ToFileString()
        {
            return $"{Id}|{Name}|{Email}|{Address}|{Age}|{Grade}";
        }

        public static Student FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                throw new ArgumentException("Dòng dữ liệu không hợp lệ.", nameof(line));
            }

            var parts = line.Split('|');
            if (parts.Length != 6)
            {
                throw new FormatException("Dòng dữ liệu phải chứa 6 trường, phân tách bằng '|'.");
            }

            return new Student
            {
                Id = int.Parse(parts[0].Trim()),
                Name = parts[1].Trim(),
                Email = parts[2].Trim(),
                Address = parts[3].Trim(),
                Age = int.Parse(parts[4].Trim()),
                Grade = parts[5].Trim()
            };
        }
    }
}
