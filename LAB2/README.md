# Lab 2 — Quản lý Sinh viên (SQL Server)

Ứng dụng **Console** quản lý sinh viên trên **.NET**, dữ liệu tập trung tại **Microsoft SQL Server**, truy vấn bằng **Dapper** và **Microsoft.Data.SqlClient**, toàn bộ thao tác dữ liệu theo mô hình **bất đồng bộ (async/await)**.

---

## Mục lục

- [Tổng quan kiến trúc](#tổng-quan-kiến-trúc-two-tier)
- [Công nghệ](#công-nghệ)
- [Tính năng](#tính-năng)
- [Cấu trúc dự án](#cấu-trúc-dự-án)
- [Cài đặt và cấu hình](#cài-đặt-và-cấu-hình)
- [Chạy ứng dụng](#chạy-ứng-dụng)

---

## Tổng quan kiến trúc (Two-Tier)

Dự án tuân thủ **Two-Tier Architecture (2 lớp)** trong bài toán điển hình:

| Tầng | Thành phần | Vai trò |
|------|------------|---------|
| **Tầng ứng dụng (Client)** | `StudentUI`, `StudentService`, `IStudentService` | Giao diện console, luồng nghiệp vụ, điều phối Repository |
| **Tầng dữ liệu (Server)** | **SQL Server** + bảng `Students` | Lưu trữ tập trung, nhất quán, hỗ trợ truy vấn phức tạp |

Trong mã nguồn, tầng truy cập CSDL được đóng gói trong **`StudentRepository`** (Dapper + `SqlConnection`), tách biệt với UI và Service — phù hợp mô hình **Client → Database** với lớp truy cập dữ liệu rõ ràng.

```text
┌──────────────────────────────────────────────┐
│  Client Tier                                  │
│  StudentUI  →  IStudentService / StudentService│
│                      ↓                        │
│              StudentRepository                │
└──────────────────────┬───────────────────────┘
                       │  SQL + tham số hóa
                       ▼
┌──────────────────────────────────────────────┐
│  Data Tier — SQL Server (StudentDB)           │
│  Bảng: Students                               │
└──────────────────────────────────────────────┘
```

---

## Công nghệ

| Thành phần | Ghi chú |
|------------|---------|
| **Ngôn ngữ / runtime** | C#, **.NET 8** |
| **Giao diện** | Console App |
| **CSDL** | **Microsoft SQL Server** |
| **Micro-ORM** | **Dapper** — ánh xạ kết quả SQL → object, thực thi tham số hóa |
| **Kết nối** | **Microsoft.Data.SqlClient** (`SqlConnection`) |
| **Lập trình** | **async / await**, `Task` cho I/O CSDL |

---

## Tính năng

- **CRUD đầy đủ**: thêm, sửa, xóa, hiển thị danh sách sinh viên (Id do **IDENTITY** tự tăng).
- **Tìm kiếm trên database**: một từ khóa — khớp **Id** (nếu nhập số hợp lệ) hoặc tìm kiểu **LIKE** trên **Name**, **Address**, **Grade**; câu lệnh dùng tham số để an toàn trước SQL injection.
- **UTF-8** trên Console để hiển thị tiếng Việt ổn định.

---

## Cấu trúc dự án

```
LAB2/
├── StudentManagement.csproj   # Tham chiếu NuGet: Dapper, Microsoft.Data.SqlClient
├── Program.cs                 # Điểm vào, Connection String, khởi tạo DI thủ công
├── Student.cs                 # Model (Id, Name, Email, Address, Age, Grade)
├── StudentRepository.cs       # Tầng dữ liệu — SqlConnection + Dapper (async)
├── StudentService.cs          # IStudentService + StudentService (nghiệp vụ)
├── StudentUI.cs               # Menu console, gọi IStudentService qua await
└── StudentDB.sql              # Script tạo database & bảng Students
```

### Các file quan trọng

| File | Mô tả |
|------|--------|
| **`IStudentService`** | Định nghĩa trong **`StudentService.cs`**: hợp đồng tầng nghiệp vụ (`GetAllAsync`, `GetAsync`, `AddStudentAsync`, `UpdateStudentAsync`, `DeleteStudentAsync`, `SearchAsync`). `StudentUI` phụ thuộc vào interface này. |
| **`StudentRepository.cs`** | Kết nối **SQL Server** qua `Microsoft.Data.SqlClient`, thực thi truy vấn bằng **Dapper** (`QueryAsync`, `ExecuteAsync`, `ExecuteScalarAsync` cho `SCOPE_IDENTITY`). |
| **`Program.cs`** | Thiết lập **Connection String** (mặc định trỏ `StudentDB` trên instance cục bộ), dựng chuỗi `Repository → Service → UI`, gọi `await ui.RunAsync()`. |

---

## Cài đặt và cấu hình

### Yêu cầu trước

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) hoặc mới hơn  
- **SQL Server** (hoặc LocalDB / Express) đang chạy và cho phép kết nối

### 1. Clone / mở thư mục dự án

```bash
cd LAB2
```

### 2. Thêm gói NuGet (nếu tạo project mới hoặc thiếu package)

Từ thư mục chứa `StudentManagement.csproj`:

```bash
dotnet add package Dapper --version 2.1.66
dotnet add package Microsoft.Data.SqlClient --version 6.0.1
```

> Trong repo hiện tại, các gói đã khai báo trong `.csproj`; lệnh trên dùng khi tái tạo project hoặc đồng bộ môi trường.

### 3. Tạo database và bảng

Chạy script **`StudentDB.sql`** trên SQL Server (SSMS, Azure Data Studio, hoặc `sqlcmd`):

```bash
sqlcmd -S . -E -i StudentDB.sql
```

*(Điều chỉnh `-S` theo instance: ví dụ `localhost\SQLEXPRESS`, hoặc dùng giao diện SSMS và mở file `StudentDB.sql` → Execute.)*

Script tạo database **`StudentDB`** và bảng **`Students`** với khóa **`Id`** kiểu `IDENTITY`.

### 4. Cấu hình Connection String

Sửa hằng số trong **`Program.cs`** cho khớp môi trường của bạn:

```csharp
const string connectionString =
    "Server=.;Database=StudentDB;Integrated Security=true;TrustServerCertificate=true;";
```

Ví dụ chỉnh `Server`:

| Môi trường | Ví dụ `Server=` |
|------------|------------------|
| Default instance cục bộ | `.` hoặc `localhost` |
| SQL Express | `localhost\SQLEXPRESS` |
| LocalDB | `(localdb)\mssqllocaldb` |

Nếu dùng **SQL Authentication**, thay bằng dạng:

`Server=...;Database=StudentDB;User Id=...;Password=...;TrustServerCertificate=true;`

---

## Chạy ứng dụng

```bash
dotnet run --project .\StudentManagement.csproj
```

Hoặc từ thư mục `LAB2`:

```bash
dotnet run
```

Đảm bảo SQL Server đã chạy, database và bảng đã được tạo trước khi chọn các chức năng CRUD hoặc tìm kiếm trên menu.

---

## Ghi chú

- **`TrustServerCertificate=true`** trong chuỗi mẫu thường dùng khi học/lab cục bộ; môi trường production cần cấu hình chứng chỉ TLS phù hợp.  
- Nếu build báo không copy được file trong `bin\Debug`, hãy dừng tiến trình `dotnet run` đang chạy rồi build lại.

---

*Tài liệu này mô tả **Lab 2 — Quản lý Sinh viên (SQL Server)**.*
