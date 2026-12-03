# Danh mục tài liệu GS

**Cài đặt, cấu hình SQL Server/Gmail, chạy demo và tiến độ:** xem [README chính](../README.md). Chỉ duy trì hướng dẫn chạy ở đó để tránh nhiều bản lệch nhau.

## Tìm tài liệu theo nhu cầu

| Nội dung | Nơi lưu |
| --- | --- |
| Backlog, phân công, Sprint Review và Retrospective | [Workbook Scrum của nhóm](Nhom8_Scrum_GiaSuOnline.xlsx) |
| Các thành phần liên kết ra sao, vai trò thư mục, thiết kế booking | [Kiến trúc dự án](ARCHITECTURE.md) |
| Kết quả Sprint 1–2, số liệu và giới hạn kiểm chứng | [Báo cáo tổng hợp kiểm thử](testing/README.md) |
| Đặc tả ca kiểm thử và báo cáo thực thi đang cập nhật | [Test cases và execution report](testing/TEST_CASES_AND_EXECUTION_REPORT.md) |
| Đề xuất/kế hoạch ban đầu của Nhóm 8 | [Phiếu đề xuất](project/8-KeHoachDA_PhieuDeXuat.docx) |
| Hướng dẫn học phần, mẫu báo cáo, kỹ năng nhóm, phụ lục và BM01/BM02 | [coursework/guides/](coursework/guides/) |
| Mẫu kế hoạch, Sprint Backlog/Review/Retrospective và ví dụ US/task | [coursework/templates/](coursework/templates/) |
| Kiểm chứng email thật Sprint 1 | [smtp-check.json](evidence/sprint-01/smtp-check.json) |
| Kết quả kỹ thuật và ảnh demo Sprint 2 | [Minh chứng Sprint 2](evidence/sprint-02/) |
| ERD tài khoản/hồ sơ | [Sơ đồ Sprint 1](../database/diagrams/SPRINT_1_ERD.md) |

## Cấu trúc

```text
docs/
├── README.md                         Danh mục này
├── ARCHITECTURE.md                   Kiến trúc và cách đọc mã
├── Nhom8_Scrum_GiaSuOnline.xlsx      Workbook làm việc của nhóm
├── project/                         Đề xuất gốc của nhóm
├── coursework/
│   ├── guides/                      PDF hướng dẫn học phần
│   └── templates/                   Biểu mẫu Word/Excel và ví dụ
├── testing/
│   ├── README.md                    Lịch sử kiểm chứng Sprint 1–2
│   └── TEST_CASES_AND_EXECUTION_REPORT.md
└── evidence/
    ├── sprint-01/                   Minh chứng SMTP
    └── sprint-02/                   JSON kiểm chứng và ảnh demo
```

## Phân biệt tài liệu nguồn và kết quả dự án

- Workbook Scrum là nơi nhóm cập nhật kế hoạch và biên bản; lần sắp xếp này giữ nguyên nội dung và vị trí workbook.
- Tệp Word/Excel/PDF nguồn được giữ nguyên nội dung, chỉ chuyển vào `project/` hoặc `coursework/`. `US-TASK_SprintGoal.xlsx` là ví dụ giao đồ ăn/nhà hàng, không phải yêu cầu của GS.
- Kiến trúc đã gộp phần tổng quan, cấu trúc, giải thích MVC và thiết kế Sprint 2. Báo cáo kiểm thử đã gộp kết quả Sprint 1–2; báo cáo test case mới vẫn được giữ riêng.
- Các README giữ chỗ và trang chỉ dẫn vòng lại README chính đã được bỏ. Khi có biên bản/báo cáo mới, thêm vào khu vực tương ứng rồi cập nhật bảng trên.
- Không đưa mật khẩu, token hay thông tin cá nhân ngoài phạm vi được phép vào minh chứng.

Bản sao trước khi dọn được lưu cục bộ trong `.local/docs-cleanup/`, Git bỏ qua; không phải tài liệu cần nộp.
