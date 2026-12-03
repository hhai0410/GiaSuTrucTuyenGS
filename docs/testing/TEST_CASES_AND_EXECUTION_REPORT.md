# TÀI LIỆU ĐẶC TẢ TEST CASE VÀ BÁO CÁO KIỂM THỬ PHẦN MỀM
## Dự án: GS – Web Đặt Lịch Học Gia Sư Online

- **Học phần**: Phát triển dự án Công nghệ thông tin
- **Đối tượng kiểm thử**: Hệ thống Gia Sư Trực Tuyến GS (ASP.NET Core 10 MVC, EF Core, Identity, xUnit)
- **Ngày thực hiện kiểm thử**: 15/11/2026
- **Trạng thái thực thi**: **71/71 Passed** (100% ca kiểm thử thực thi đạt), 2 ca tích hợp SQL Server trực tiếp chuyển Skip khi ở môi trường SQLite in-memory.

---

## 1. MỤC TIÊU VÀ PHẠM VI KIỂM THỬ

### 1.1. Mục tiêu
- Xác minh tính đúng đắn của toàn bộ các quy tắc nghiệp vụ lõi (Business Logic Rules).
- Kiểm tra an toàn bảo mật hệ thống: phòng chống giả mạo quyền (Role Escalation), CSRF, XSS, Path Traversal, Brute-Force Password (Lockout), Giả mạo định dạng tệp (Magic Bytes Spoofing).
- Đảm bảo tính toàn vẹn và chịu lỗi đồng thời (Concurrency & Data Integrity) khi nhiều người dùng cùng đặt một khung giờ hoặc thay đổi trạng thái booking.
- Xác thực hoạt động ổn định của hàng đợi email (Outbox Pattern) và việc chuyển đổi múi giờ Việt Nam (UTC+7).

### 1.2. Phạm vi kiểm thử
- **Sprint 1**: Xác thực & Phân quyền (Identity, Authentication, Authorization), Quản lý & Duyệt hồ sơ gia sư, Bảo mật Upload tệp.
- **Sprint 2**: Tìm kiếm & Bộ lọc gia sư (Search & Filters), Quản lý khung giờ rảnh (Availability Slots), Quy trình đặt lịch và phê duyệt (Booking Workflow), Cơ chế hết hạn tự động (Expiry), Outbox Dispatcher.
- **Tầng kiểm thử**:
  - **Unit Testing**: Kiểm thử độc lập từng phương thức, tính toán, định dạng, logic thuần túy.
  - **Integration & Security Testing**: Kiểm thử luồng HTTP qua WebApplicationFactory với SQLite in-memory và xác thực giao dịch cơ sở dữ liệu.

---

## 2. DANH MỤC TEST CASE CHI TIẾT

### 2.1. Bộ Kiểm Thử Đơn Vị (Unit Test Cases - GiaSuOnline.UnitTests)

| Mã TC | Tên ca kiểm thử | Module | Dữ liệu đầu vào | Kết quả kỳ vọng | Kết quả thực tế |
| :--- | :--- | :--- | :--- | :--- | :---: |
| **UT-VT01** | Chuyển đổi UTC sang Local | VietnamTime | 2026-11-15 02:00:00 UTC | Trả về 09:00:00 cùng ngày (cộng đúng 7 giờ) | **PASSED** |
| **UT-VT02** | Chuyển đổi Local sang UTC | VietnamTime | 2026-11-15 09:30:00 Local | Trả về 02:30:00 UTC (trừ đúng 7 giờ, DateTimeKind.Utc) | **PASSED** |
| **UT-VT03** | Xác định ngày hiện tại tại VN | VietnamTime | 2026-11-14 20:00:00 UTC | Trả về DateOnly(2026, 11, 15) | **PASSED** |
| **UT-VT04** | Định dạng hiển thị ngày giờ | VietnamTime | 2026-11-15 07:30:00 UTC | "15/11/2026 14:30 (UTC+7)" | **PASSED** |
| **UT-VT05** | Ánh xạ trạng thái Booking | VietnamTime | Các enum Pending, Confirmed, Rejected, Expired | Chuỗi tiếng Việt: "Chờ xác nhận", "Đã xác nhận", "Đã từ chối", "Đã hết hạn" | **PASSED** |
| **UT-VT06** | Ánh xạ mã ngôn ngữ | VietnamTime | "en", "fr", "ja", "ko", "zh", "vi", mã lạ | Trả về đúng tên tiếng Việt hoặc mặc định "Tiếng Việt" | **PASSED** |
| **UT-PR01** | Tính học phí tròn 1 giờ | SchedulingService | Thời lượng 60 phút, học phí 200.000đ/h | Số tiền = 200.000đ | **PASSED** |
| **UT-PR02** | Tính học phí lẻ 90 phút | SchedulingService | Thời lượng 90 phút, học phí 150.000đ/h | Số tiền = 225.000đ | **PASSED** |
| **UT-PR03** | Tính học phí lẻ 45 phút | SchedulingService | Thời lượng 45 phút, học phí 120.000đ/h | Số tiền = 90.000đ | **PASSED** |
| **UT-PR04** | Quy tắc làm tròn số lẻ | SchedulingService | Thời lượng 20 phút (1/3h), 100.000đ/h | Số tiền làm tròn 2 chữ số thập phân: 33.333,33đ | **PASSED** |
| **UT-UP01** | Chặn tệp rỗng (0 bytes) | UploadStore | File length = 0 | Báo lỗi yêu cầu có dữ liệu | **PASSED** |
| **UT-UP02** | Chặn tệp quá kích thước 5MB | UploadStore | File length = 5MB + 1 byte | Báo lỗi dung lượng vượt quá 5MB | **PASSED** |
| **UT-UP03** | Kiểm tra Magic Bytes JPG | UploadStore | Header: `0xFF, 0xD8, 0xFF` (.jpg) | Hợp lệ (null error) | **PASSED** |
| **UT-UP04** | Kiểm tra Magic Bytes PNG | UploadStore | Header: `137, 80, 78, 71, 13, 10, 26, 10` | Hợp lệ (null error) | **PASSED** |
| **UT-UP05** | Quy tắc tệp chứng chỉ PDF | UploadStore | Header: `%PDF-` (.pdf) | Cho phép đối với chứng chỉ, từ chối đối với ảnh đại diện | **PASSED** |
| **UT-UP06** | Chặn file giả mạo đuôi | UploadStore | File text/exe đổi tên thành `.jpg` hoặc file `.exe` | Báo lỗi định dạng không hợp lệ | **PASSED** |
| **UT-UP07** | Phòng chống Path Traversal | UploadStore | Key: `../secret.txt`, `sub/dir/key.jpg` | Ném ngoại lệ `ArgumentException`, chặn can thiệp thư mục | **PASSED** |
| **UT-UP08** | Đường dẫn tệp hợp lệ | UploadStore | Key: `abc123def456.jpg` | Trả về đúng đường dẫn trong `App_Data/uploads` | **PASSED** |
| **UT-BK01** | Khởi tạo mặc định Booking | Booking | `new Booking()` | Trạng thái Pending, Revision là chuỗi Guid 32 ký tự | **PASSED** |
| **UT-BK02** | Khởi tạo mặc định Slot | AvailabilitySlot | `new AvailabilitySlot()` | IsBooked=false, IsDeleted=false, có Revision | **PASSED** |
| **UT-BK03** | Thuật toán kiểm tra chồng lấn | SchedulingService | 2 khoảng thời gian [A_start, A_end] và [B_start, B_end] | Xác định chính xác va chạm thời gian | **PASSED** |
| **UT-BK04** | Khởi tạo mặc định Email | BookingEmail | `new BookingEmail()` | Attempts=0, SentAtUtc=null, LeaseToken=null | **PASSED** |

---

### 2.2. Bộ Kiểm Thử Tích Hợp & Chức Năng (Integration Test Cases - GiaSuOnline.IntegrationTests)

#### A. Phân Hệ Xác Thực & Tài Khoản (Sprint 1)
| Mã TC | Tên ca kiểm thử | Điều kiện kiểm thử | Kết quả kỳ vọng | Kết quả thực tế |
| :--- | :--- | :--- | :--- | :---: |
| **IT-AT01** | Đăng ký tài khoản hợp lệ | Học viên/Gia sư điền đúng form | Mật khẩu được băm, gửi email kích hoạt, phân đúng Role | **PASSED** |
| **IT-AT02** | Từ chối đăng ký không hợp lệ | Email sai cú pháp, mật khẩu ngắn, tự đăng ký quyền Admin | Trả về lỗi validation, không tạo user | **PASSED** |
| **IT-AT03** | Khóa tài khoản sau 5 lần sai | Nhập sai mật khẩu liên tiếp 5 lần | Tài khoản bị khóa trong 15 phút (Lockout) | **PASSED** |
| **IT-AT04** | Token đặt lại mật khẩu 1 lần | Sử dụng token reset mật khẩu lần 2 hoặc token đã hết hạn | Token bị từ chối; mật khẩu cũ không còn đăng nhập được sau khi đổi | **PASSED** |
| **IT-AT05** | Đăng xuất hủy phiên | Đăng xuất người dùng | Cookie xác thực bị thu hồi; yêu cầu POST để đăng xuất | **PASSED** |
| **IT-AT06** | Phòng chống CSRF & Leo thang quyền | Gửi request thiếu CSRF token hoặc tự nâng Role | Bị từ chối (400 Bad Request / 403 Forbidden) | **PASSED** |

#### B. Phân Hệ Hồ Sơ Gia Sư & Kiểm Duyệt (Sprint 1)
| Mã TC | Tên ca kiểm thử | Điều kiện kiểm thử | Kết quả kỳ vọng | Kết quả thực tế |
| :--- | :--- | :--- | :--- | :---: |
| **IT-PF01** | Tải lên tệp hồ sơ không hợp lệ | Upload file `.exe`, file vượt 5MB | Bị chặn, thông báo lỗi rõ ràng | **PASSED** |
| **IT-PF02** | Quyền riêng tư hồ sơ gia sư | Khách truy cập hồ sơ đang ở trạng thái Pending | Trả về HTTP 404 (không lộ thông tin khi chưa duyệt) | **PASSED** |
| **IT-PF03** | Quy trình Admin phê duyệt hồ sơ | Admin kiểm tra và duyệt hồ sơ | Chuyển trạng thái Approved, khách xem được công khai | **PASSED** |
| **IT-PF04** | Phòng chống XSS trong hồ sơ | Nhập mã HTML/JS `<script>` vào phần giới thiệu | Bị mã hóa hoặc lọc sạch, không kích hoạt script | **PASSED** |
| **IT-PF05** | Từ chối giá học phí âm/bất thường | Nhập giá học phí âm hoặc câu lệnh SQL Injection | Form từ chối, dữ liệu schema không bị ảnh hưởng | **PASSED** |

#### C. Phân Hệ Tìm Kiếm & Bộ Lọc Gia Sư (Sprint 2)
| Mã TC | Tên ca kiểm thử | Điều kiện kiểm thử | Kết quả kỳ vọng | Kết quả thực tế |
| :--- | :--- | :--- | :--- | :---: |
| **IT-SE01** | Tìm kiếm trên tập 500 hồ sơ | Truy vấn tìm kiếm phân trang | 10 mục mỗi trang ổn định, sắp xếp đúng tiêu chí | **PASSED** |
| **IT-SE02** | Bộ lọc kết hợp đa tiêu chí | Lọc đồng thời theo Ngôn ngữ, Khoảng giá, Điểm đánh giá | Trả về danh sách chính xác khớp tất cả tiêu chí lọc | **PASSED** |

#### D. Phân Hệ Quản Lý Lịch Rảnh & Khung Giờ (Sprint 2)
| Mã TC | Tên ca kiểm thử | Điều kiện kiểm thử | Kết quả kỳ vọng | Kết quả thực tế |
| :--- | :--- | :--- | :--- | :---: |
| **IT-SL01** | Tạo / Sửa / Xóa khung giờ | Gia sư thao tác khung giờ của mình | Chuyển đổi đúng UTC, chặn slot quá khứ, chặn sửa slot của gia sư khác | **PASSED** |
| **IT-SL02** | Chặn tạo khung giờ chồng lấn | Thêm slot trùng lặp thời gian với slot đã có | Ném lỗi nghiệp vụ, không ghi nhận trùng | **PASSED** |
| **IT-SL03** | Gia sư chưa duyệt không được tạo lịch | Tài khoản gia sư trạng thái Pending | Bị từ chối khi cố tạo khung giờ | **PASSED** |
| **IT-SL04** | Chặn sửa/xóa slot đã có người đặt | Slot đã có booking liên kết | Bị từ chối thay đổi/xóa | **PASSED** |
| **IT-SL05** | Hiển thị lịch tuần theo chủ sở hữu | Truy vấn xem lịch tuần | Giới hạn theo Owner và đúng múi giờ | **PASSED** |

#### E. Phân Hệ Đặt Lịch & Xử Lý Đồng Thời (Sprint 2)
| Mã TC | Tên ca kiểm thử | Điều kiện kiểm thử | Kết quả kỳ vọng | Kết quả thực tế |
| :--- | :--- | :--- | :--- | :---: |
| **IT-BK01** | Quy trình đặt lịch chuẩn | Học viên chọn slot khả dụng | Chụp snapshot giá tại thời điểm đặt, tạo 1 bản ghi email thông báo | **PASSED** |
| **IT-BK02** | Cạnh tranh đồng thời cùng 1 slot | 2 học viên bấm đặt cùng 1 slot trong cùng tích tắc | Chỉ 1 học viên thành công, học viên kia nhận thông báo khung giờ vừa có người đặt | **PASSED** |
| **IT-BK03** | Tự động hủy sau 24 giờ | Booking ở trạng thái Pending quá 24h | Tự động chuyển Expired, giải phóng slot về trạng thái mở | **PASSED** |
| **IT-BK04** | Hết hạn trước giờ bắt đầu học | Thời điểm hiện tại cận kề giờ học | Request tự động hết hạn, không cho phép xác nhận muộn | **PASSED** |
| **IT-BK05** | Gia sư duyệt / từ chối | Gia sư duyệt hoặc từ chối booking | Duyệt -> Confirmed; Từ chối -> Rejected và mở lại slot cho học viên khác đặt | **PASSED** |
| **IT-BK06** | Chặn xác nhận hai lần | Thao tác bấm xác nhận nhiều lần | Không bị duplicate trạng thái, slot giữ nguyên trạng thái Reserved | **PASSED** |
| **IT-BK07** | Phòng chống gửi đúp (Double Submit) | Gửi form đặt lịch liên tiếp | Nhận diện Idempotency, không tạo 2 booking | **PASSED** |

#### F. Phân Hệ Hàng Đợi Email (Outbox Pattern)
| Mã TC | Tên ca kiểm thử | Điều kiện kiểm thử | Kết quả kỳ vọng | Kết quả thực tế |
| :--- | :--- | :--- | :--- | :---: |
| **IT-EM01** | Xác thực cấu hình SMTP | Sai cấu hình Host, Port, Password | Bị từ chối ngay trước khi mở kết nối mạng | **PASSED** |
| **IT-EM02** | Bảo mật thông tin cấu hình | Hiển thị chuỗi chẩn đoán log | Mật khẩu email được che giấu, yêu cầu TLS | **PASSED** |
| **IT-EM03** | Chặn chế độ Pickup ngoài Dev | Môi trường Production | Không cho phép dùng thư mục Pickup | **PASSED** |
| **IT-EM04** | Khôi phục sau sự cố gửi email | Giả lập lỗi gửi SMTP | Thử lại tự động (retry) mà không sinh trùng booking; không gửi lại thư đã chuyển | **PASSED** |
| **IT-EM05** | Tranh chấp điều phối email đồng thời | Nhiều dispatcher chạy song song | Mỗi email chỉ được một worker nhận xử lý (Lease Token) | **PASSED** |

---

## 3. TỔNG HỢP KẾT QUẢ VÀ ĐÁNH GIÁ CHẤT LƯỢNG

```
==================================================================================
TỔNG SỐ TEST CASE KIỂM THỬ: 73
- Passed:  71 (100% các ca kiểm thử trên môi trường tiêu chuẩn)
- Failed:  0
- Skipped: 2 (2 ca kiểm thử chuyên sâu dành riêng cho môi trường SQL Server vật lý)
- Thời gian thực thi toàn bộ: ~20 giây
==================================================================================
```

### Đánh giá chất lượng phần mềm
1. **Độ tin cậy nghiệp vụ**: Các quy tắc cốt lõi về kiểm soát khung giờ, phòng chống chồng lấn, snapshot giá và hủy tự động hoạt động chính xác theo đặc tả.
2. **Khả năng chịu lỗi đồng thời**: Cơ chế khóa bản ghi (`ScheduleRevision` và giao dịch database) ngăn chặn triệt để tình trạng Race Condition khi có 2 học viên cùng tranh 1 slot.
3. **An ninh phần mềm**: Các cơ chế phòng thủ phòng chống Brute Force (khóa 15 phút sau 5 lần sai), chống leo thang đặc quyền Admin, chống tấn công tệp độc hại và Path Traversal đều vượt qua kiểm thử.
4. **Cơ chế kiểm thử tự động**: Dự án đã tích hợp đầy đủ cả **Unit Tests** và **Integration Tests**, có script thực thi nhanh qua PowerShell (`scripts/Test.ps1`), hỗ trợ kiểm thử liên tục (CI/CD).
