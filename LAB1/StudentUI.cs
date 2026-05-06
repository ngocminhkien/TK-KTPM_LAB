using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
{
    public class StudentUI
    {
        private readonly StudentService _service;

        public StudentUI(StudentService service)
        {
            _service = service;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== QUẢN LÝ SINH VIÊN ===");
                Console.WriteLine("1. Hiển thị danh sách sinh viên");
                Console.WriteLine("2. Thêm sinh viên");
                Console.WriteLine("3. Sửa sinh viên");
                Console.WriteLine("4. Xóa sinh viên");
                Console.WriteLine("5. Tìm kiếm sinh viên");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                var choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ShowAll();
                        break;
                    case "2":
                        AddStudent();
                        break;
                    case "3":
                        UpdateStudent();
                        break;
                    case "4":
                        DeleteStudent();
                        break;
                    case "5":
                        SearchStudents();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Nhấn Enter để thử lại.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void ShowAll()
        {
            var students = _service.GetAll();
            Console.WriteLine("\n--- DANH SÁCH SINH VIÊN ---");
            if (!students.Any())
            {
                Console.WriteLine("Chưa có sinh viên nào.");
            }
            else
            {
                foreach (var student in students)
                {
                    Console.WriteLine(student);
                }
            }

            Pause();
        }

        private void AddStudent()
        {
            Console.WriteLine("\n--- THÊM SINH VIÊN ---");
            var name = ReadRequired("Tên");
            var email = ReadRequired("Email");
            var address = ReadRequired("Địa chỉ");
            var age = ReadInt("Tuổi");
            var grade = ReadRequired("Lớp");

            _service.AddStudent(name, email, address, age, grade);
            Console.WriteLine("Thêm sinh viên thành công.");
            Pause();
        }

        private void UpdateStudent()
        {
            Console.WriteLine("\n--- SỬA SINH VIÊN ---");
            var id = ReadInt("Nhập ID sinh viên cần sửa");
            var student = _service.GetById(id);
            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên với ID này.");
                Pause();
                return;
            }

            Console.WriteLine("Nhập thông tin mới. Nhấn Enter để giữ nguyên giá trị cũ.");
            var name = ReadOptional("Tên", student.Name);
            var email = ReadOptional("Email", student.Email);
            var address = ReadOptional("Địa chỉ", student.Address);
            var age = ReadIntOptional("Tuổi", student.Age);
            var grade = ReadOptional("Lớp", student.Grade);

            _service.UpdateStudent(id, name, email, address, age, grade);
            Console.WriteLine("Cập nhật sinh viên thành công.");
            Pause();
        }

        private void DeleteStudent()
        {
            Console.WriteLine("\n--- XÓA SINH VIÊN ---");
            var id = ReadInt("Nhập ID sinh viên cần xóa");
            if (_service.DeleteStudent(id))
            {
                Console.WriteLine("Xóa sinh viên thành công.");
            }
            else
            {
                Console.WriteLine("Không tìm thấy sinh viên với ID này.");
            }

            Pause();
        }

        private void SearchStudents()
        {
            Console.WriteLine("\n--- TÌM KIẾM SINH VIÊN ---");
            Console.Write("Nhập ID, tên, địa chỉ hoặc lớp tìm kiếm: ");
            var query = Console.ReadLine()?.Trim() ?? string.Empty;
            var results = _service.Search(query);

            Console.WriteLine($"\nKết quả tìm kiếm ({results.Count}):");
            if (!results.Any())
            {
                Console.WriteLine("Không tìm thấy sinh viên phù hợp.");
            }
            else
            {
                foreach (var student in results)
                {
                    Console.WriteLine(student);
                }
            }
            Pause();

            Pause();
        }

        private static string ReadRequired(string fieldName)
        {
            while (true)
            {
                Console.Write($"{fieldName}: ");
                var value = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }

                Console.WriteLine($"{fieldName} không được để trống.");
            }
        }

        private static string ReadOptional(string fieldName, string currentValue)
        {
            Console.Write($"{fieldName} [{currentValue}]: ");
            var value = Console.ReadLine()?.Trim();
            return string.IsNullOrWhiteSpace(value) ? currentValue : value;
        }

        private static int ReadInt(string fieldName)
        {
            while (true)
            {
                Console.Write($"{fieldName}: ");
                var value = Console.ReadLine()?.Trim();
                if (int.TryParse(value, out var number) && number > 0)
                {
                    return number;
                }

                Console.WriteLine($"{fieldName} phải là số nguyên dương.");
            }
        }

        private static int ReadIntOptional(string fieldName, int currentValue)
        {
            while (true)
            {
                Console.Write($"{fieldName} [{currentValue}]: ");
                var value = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(value))
                {
                    return currentValue;
                }

                if (int.TryParse(value, out var number) && number > 0)
                {
                    return number;
                }

                Console.WriteLine($"{fieldName} phải là số nguyên dương.");
            }
        }

        private static void Pause()
        {
            Console.WriteLine("\nNhấn Enter để tiếp tục...");
            Console.ReadLine();
        }
    }
}
