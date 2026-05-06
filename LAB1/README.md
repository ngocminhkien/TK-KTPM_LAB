# 🎓 Lab 1 — Quản lý Sinh viên

Ứng dụng **Console** quản lý sinh viên trên nền **C# / .NET**, lưu trữ dữ liệu trên **File System** (`students.txt`), thể hiện tư duy **phân tầng** rõ ràng ngay trong kiến trúc **One-Tier**.

---

## 📌 Tổng quan

| Mục | Mô tả |
|-----|--------|
| 🏗️ **Kiến trúc** | **One-Tier** — toàn bộ chạy trong một process; vẫn **tách biệt 3 phần**: **UI → Logic → Data** |
| 💻 **Công nghệ** | C#, **.NET 8** Console App |
| 💾 **Lưu trữ** | File văn bản `students.txt` (cùng thư mục ứng dụng khi chạy) |
| 📦 **Namespace** | `StudentManagement` |

---

## 🧱 Kiến trúc & luồng dữ liệu

```text
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────────────┐
│   StudentUI      │ ──▶ │ StudentService   │ ──▶ │ StudentRepository       │
│   (Giao diện)    │     │ (Nghiệp vụ)       │     │ (Dữ liệu / File)        │
└─────────────────┘     └──────────────────┘     └───────────┬─────────────┘
                                                                │
                                                                ▼
                                                        ┌───────────────┐
                                                        │ students.txt  │
                                                        └───────────────┘
```

- **UI** chỉ tương tác với người dùng và gọi **Service**.
- **Service** xử lý quy tắc nghiệp vụ, ghép dữ liệu từ **Repository**.
- **Repository** đọc/ghi file, **không** chứa logic trình bày.

---

## ⚡ Tính năng

| Icon | Chức năng | Ghi chú |
|:----:|-----------|---------|
| 📋 | **Hiển thị danh sách** | Đọc dữ liệu từ file và in ra console |
| ➕ | **Thêm sinh viên** | **ID tự động** tăng (`_nextId`), không nhập tay |
| ✏️ | **Sửa sinh viên** | Cập nhật theo ID; có thể giữ giá trị cũ khi bỏ trống ô nhập |
| 🗑️ | **Xóa sinh viên** | Xóa theo ID |
| 🔍 | **Tìm kiếm** | Theo **Id**, **Name**, **Address**, **Grade** (hỗ trợ nhiều tiêu chí trong một truy vấn) |

---

## 📂 Cấu trúc file mã nguồn

| File | Vai trò |
|------|---------|
| 📄 **`Student.cs`** | **Model / thực thể**: định nghĩa thuộc tính sinh viên (`Id`, `Name`, `Email`, `Address`, `Age`, `Grade`), chuyển đổi sang/chuỗi dòng file (`ToFileString` / `FromFileString`), `ToString()` hiển thị. |
| 🗃️ **`StudentRepository.cs`** | **Tầng dữ liệu**: đường dẫn file, nạp/ghi `students.txt`, CRUD trên `List<Student>`, quản lý **ID tự tăng** sau khi load. |
| ⚙️ **`StudentService.cs`** | **Tầng nghiệp vụ**: trung gian giữa UI và Repository — lấy danh sách, tìm theo ID, thêm/sửa/xóa, **tìm kiếm** theo nhiều trường. |
| 🖥️ **`StudentUI.cs`** | **Tầng giao diện**: menu console, nhập liệu, gọi Service, tạm dừng chờ Enter. |
| 🚀 **`Program.cs`** | **Điểm vào**: cấu hình **UTF-8** cho console; tạo đường dẫn `students.txt`; khởi tạo **Repository → Service → UI** và `Run()`. |

---

## 📄 Định dạng `students.txt`

Mỗi dòng là một sinh viên, các trường phân tách bởi **`|`**:

```text
Id|Name|Email|Address|Age|Grade
```

Ứng dụng tự tạo/ghi file trong thư mục chạy (`AppContext.BaseDirectory`).

---

## 🛠️ Yêu cầu môi trường

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) trở lên  
- Kiểm tra: `dotnet --version`

---

## ▶️ Hướng dẫn chạy

Trong thư mục chứa file dự án (có `StudentManagement.csproj`):

```bash
dotnet run
```

Hoặc chỉ định đường dẫn project:

```bash
dotnet run --project .\StudentManagement.csproj
```

Sau khi chạy, chọn chức năng theo menu trên console. Dữ liệu được lưu vào **`students.txt`** sau các thao tác thêm/sửa/xóa.

---

## 📝 Ghi chú

- Giao diện dùng **UTF-8** để hiển thị tiếng Việt ổn định trên Windows Console.
- Lab 1 là nền tảng One-Tier có **tách lớp**: dễ nâng cấp sang lab kế tiếp (ví dụ thay Repository bằng cơ sở dữ liệu) mà ít phải sửa UI.

---

*Tài liệu này mô tả dự án **Lab 1 — Quản lý Sinh viên** trong repo `KT&TKPM`.*
