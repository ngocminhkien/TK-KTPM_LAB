using System;
using System.IO;
using System.Text;

namespace StudentManagement
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var filePath = Path.Combine(AppContext.BaseDirectory, "students.txt");
            var repository = new StudentRepository(filePath);
            var service = new StudentService(repository);
            var ui = new StudentUI(service);

            ui.Run();
        }
    }
}
