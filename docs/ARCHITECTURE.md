# Kiến trúc và cách đọc dự án GS

Hướng dẫn cài đặt, chạy và tiến độ nằm ở [README chính](../README.md). Kế hoạch nghiệp vụ nằm trong [workbook Scrum](Nhom8_Scrum_GiaSuOnline.xlsx); biểu mẫu học phần chỉ là nguồn tham khảo, không tự trở thành yêu cầu sản phẩm.

## Các thành phần liên kết như thế nào?

Ứng dụng dùng C# và ASP.NET Core MVC. C# có class, method và interface khá gần Java; kiến thức HTML/CSS/JavaScript và SQL được dùng trực tiếp trong dự án này.

```mermaid
flowchart LR
    A[Trình duyệt: HTML/CSS/JS] -->|HTTPS| B[Controller: nhận request, kiểm tra quyền]
    B --> C[Service: xử lý nghiệp vụ]
    C --> D[EF Core: chuyển thao tác C# thành SQL]
    D --> E[(SQL Server)]
    B --> F[Razor + ViewModel: tạo trang HTML]
    F --> A
    B --> G[Identity: tài khoản và cookie]
    C --> H[Email: Pickup hoặc SMTP]
```

Ví dụ gia sư bấm **Lưu hồ sơ**:

1. Razor tạo form HTML; JavaScript hỗ trợ chia bước và xem trước ảnh; Bootstrap/CSS tạo bố cục.
2. Trình duyệt gửi POST đến `TutorProfilesController.Edit`. Máy chủ kiểm tra đăng nhập, vai trò Tutor và anti-forgery token.
3. Controller nhận `ProfileForm`, kiểm tra dữ liệu. Kiểm tra bằng JavaScript chỉ hỗ trợ nhập liệu; máy chủ quyết định có chấp nhận hay không.
4. `ProfileService.SaveAsync` tìm hồ sơ đúng chủ, cập nhật môn dạy và đưa về Chờ duyệt. `UploadStore` đặt tên tệp ngẫu nhiên, lưu ngoài `wwwroot`.
5. `ApplicationDbContext` dùng EF Core gửi SQL có tham số tới SQL Server. Sau khi lưu, Controller chuyển về trang hồ sơ; Razor kết hợp dữ liệu và HTML để hiển thị.

SSMS là công cụ để xem/quản trị SQL Server, không phải máy chủ chạy web. Identity quản lý tài khoản, băm mật khẩu và cookie; không lưu mật khẩu gốc. Ẩn nút trên giao diện không thay thế kiểm tra quyền và quyền sở hữu tại máy chủ.

## Bản đồ mã nguồn hiện tại

Các đường dẫn trong bảng tính từ thư mục gốc repository.

| Tệp/thư mục | Vai trò |
| --- | --- |
| `README.md` | Cách chạy, cấu hình SQL/SMTP, demo và tiến độ từng task |
| `GiaSuOnline.sln`, `global.json` | Tập hợp project và chọn phiên bản .NET SDK |
| `src/GiaSuOnline.Web/GiaSuOnline.Web.csproj` | Khai báo project web và thư viện phụ thuộc |
| `src/GiaSuOnline.Web/Program.cs` | Khởi tạo dịch vụ, Identity, kết nối dữ liệu, bảo mật và route |
| `Controllers/`, `Areas/Admin/` trong project web | Nhận request; xử lý màn hình người dùng/quản trị |
| `Models/`, `ViewModels/` | Thực thể dữ liệu và dữ liệu form/trang; form không được tự sửa quyền hoặc trạng thái nội bộ |
| `Services/` | Nghiệp vụ hồ sơ, tìm kiếm, lịch rảnh, booking và lưu tệp |
| `Data/`, `Data/Migrations/` | DbContext, dữ liệu khởi tạo và lịch sử thay đổi cấu trúc CSDL |
| `Integrations/Email/`, `Options/` | Gửi email và kiểm tra cấu hình |
| `Jobs/` | Quét booking hết hạn và gửi thư từ outbox |
| `Views/`, `wwwroot/` | Razor, CSS, JavaScript, Bootstrap và FullCalendar |
| `App_Data/` trong project web | Dữ liệu chạy cục bộ: tệp riêng tư, thư Pickup; Git bỏ qua |
| `scripts/` | Chuẩn bị môi trường, chạy/dừng, cấu hình SMTP, demo và kiểm thử |
| `tests/GiaSuOnline.IntegrationTests/` | Kiểm thử luồng HTTP, dữ liệu và nghiệp vụ kết hợp |
| `tests/GiaSuOnline.UnitTests/` | Kiểm thử riêng các quy tắc thời gian, giá, upload và điều kiện đặt lịch |
| `tests/e2e/` | Khung dự kiến cho kiểm thử xuyên suốt trình duyệt; chưa phải bộ test tự động hoàn chỉnh |
| `database/diagrams/` | Sơ đồ dữ liệu |
| `docs/` | Tài liệu dự án, nguồn học phần và minh chứng; xem [danh mục](README.md) |
| `.local/`, `.tools/`, `bin/`, `obj/` | Cấu hình/công cụ cục bộ và đầu ra build; Git bỏ qua |

Nên đọc `Program.cs` → Models/ViewModels → `TutorProfilesController` → `ProfileService` → Views → test liên quan. [ERD Sprint 1](../database/diagrams/SPRINT_1_ERD.md) mô tả phần tài khoản/hồ sơ; phần lịch và booking được trình bày bên dưới.

## Phạm vi và phối hợp

Ba vai trò chính là Student, Tutor, Admin; khách xem được hồ sơ đã duyệt. Sprint 1 triển khai tài khoản, hồ sơ, kiểm duyệt và bảo mật; Sprint 2 bổ sung tìm kiếm, lịch rảnh, đặt lịch và phản hồi yêu cầu. Trạng thái triển khai và nghiệm thu được phân biệt tại [README chính](../README.md#tien-do); không suy ra hoàn thành chỉ từ một ô kế hoạch.

Phân công trong tài liệu: SV1 PO/QA, SV2 Scrum Master/DevOps/tài liệu, SV3 backend, SV4 giao diện, SV5 CSDL/backend/job. Thành viên có thể phối hợp sửa các phần khác qua review.

Những quyết định còn cần thống nhất cho giai đoạn tiếp theo:

- Thanh toán: lựa chọn VNPay/MoMo sandbox; chỉ thanh toán sau xác nhận, kiểm tra chữ ký và xử lý callback đúng một lần.
- Phòng học: thống nhất Jitsi nhúng hay quản lý link Meet/Zoom. Bảo vệ trang chứa link chưa chứng minh người ngoài không thể vào phòng của nhà cung cấp.
- Đánh giá: US05/US06 có đọc/lọc đánh giá trong khi US15 thuộc mở rộng; cần thống nhất phạm vi tạo đánh giá và UAT của US20. Dữ liệu đánh giá demo không chứng minh đã triển khai US15.
- US10, US11, US13, US15–US18 là phần mở rộng theo tài liệu ban đầu. Email xác nhận, khôi phục và kết quả duyệt vẫn thuộc chức năng lõi; không chờ US16 nhắc lịch.
- Báo cáo, slide và minh chứng Planning/Review/Retrospective là sản phẩm học phần; kết quả kỹ thuật chưa thay thế nghiệm thu của nhóm.

## Thiết kế lịch và booking (Sprint 2)



```mermaid
erDiagram
    AspNetUsers ||--o| TutorProfiles : owns
    TutorProfiles ||--o{ AvailabilitySlots : schedules
    AvailabilitySlots ||--o{ Bookings : history
    TutorProfiles ||--o{ Bookings : teaches
    AspNetUsers ||--o{ Bookings : requests
    Bookings {
        int Id PK
        int SlotId FK
        int TutorProfileId FK
        string StudentId FK
        int Status
        datetime CreatedAtUtc
        datetime ExpiresAtUtc
        datetime StartsAtUtc
        datetime EndsAtUtc
        decimal HourlyRate
        decimal Amount
        string Revision
    }
    AvailabilitySlots {
        int Id PK
        int TutorProfileId FK
        datetime StartsAtUtc
        datetime EndsAtUtc
        bool IsBooked
        bool IsDeleted
        string Revision
    }
    TutorProfiles {
        int Id PK
        string TeachingLanguage
        bigint ScheduleRevision
    }
```

### Bảo vệ đặt trùng và lịch chồng lấn

Mỗi thao tác ghi lịch/booking mở transaction rồi cập nhật ScheduleRevision của cùng TutorProfile bằng ExecuteUpdate. SQL Server giữ khóa ghi đến commit: các request/instance cùng gia sư phải lần lượt đọc lại và kiểm tra lịch. SQLite cũng nhận khóa ghi trước khi đọc trạng thái. Không dùng khóa trong bộ nhớ một web server.

Sau khi lấy khóa, service đọc lại slot, trạng thái duyệt, thời gian tương lai và revision. BookForm chỉ chứa ID/revision, không chứa StudentId/Amount đáng tin cậy. StudentId lấy từ phiên đăng nhập; giá tính trên máy chủ và lưu snapshot với thời gian. Unique filtered index trên SlotId khi Status IN (0,1) là lớp bảo vệ cuối: một slot chỉ có một Pending/Confirmed; lịch sử Rejected/Expired vẫn giữ.

Sửa/xóa slot phải đúng chủ, đúng revision và IsBooked=false. Xóa mềm bảo toàn lịch sử. Chấp nhận giữ slot, từ chối/hết hạn mở slot; mọi thay đổi này dùng cùng khóa transaction. Có kiểm thử SQL Server cho tranh slot, tranh lịch chồng lấn và race xác nhận/hết hạn.

### Thời gian và hạn phản hồi

SQL lưu UTC; form và UI dùng giờ Việt Nam UTC+7. FullCalendar render giờ Việt Nam độc lập múi giờ máy; request API chuyển lại UTC. Yêu cầu hết hạn sau 24 giờ hoặc trước khi giờ học đã bắt đầu. Worker quét 30 giây, xử lý bù lúc khởi động; quyết định confirm cũng kiểm tra hạn ngay trong transaction.

### Thông báo

BookingEmails là outbox nội bộ: recipient, subject, body, thời điểm thử lại, lease/token, attempts, SentAt và loại lỗi. Ghi thư cùng transaction với booking. Worker nhận thư bằng compare-and-update với lease 5 phút, gửi EmailSender hiện có rồi ghi SentAt; thất bại retry 2–60 phút. Không ghi mật khẩu SMTP hoặc exception đầy đủ. Đây là giao thư ít nhất một lần, có khả năng trùng nếu crash sau khi SMTP đã nhận thư.

### Nguồn kỹ thuật

- [EF Core: transaction](https://learn.microsoft.com/en-us/ef/core/saving/transactions).
- [EF Core: ExecuteUpdate và concurrency](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete).
- [FullCalendar 6: CSP nonce](https://legacy.fullcalendar.io/v6/content-security-policy).
- FullCalendar 6.1.22 standard bundle/MIT được lưu trong wwwroot/lib/fullcalendar, không tải CDN khi người dùng mở web.
