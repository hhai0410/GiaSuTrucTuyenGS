# GiaSuOnline.UnitTests

Bộ kiểm thử đơn vị (Unit Tests) cho dự án Gia Sư Trực Tuyến GS.

## Nội dung kiểm thử
1. **VietnamTimeTests**:
   - Chuyển đổi múi giờ UTC sang giờ Việt Nam (+7) và ngược lại.
   - Hàm lấy ngày hiện tại cục bộ `Today()`.
   - Định dạng chuỗi ngày giờ tiếng Việt `Format()`.
   - Ánh xạ enum `BookingStatus` sang tiếng Việt ("Chờ xác nhận", "Đã xác nhận", "Đã từ chối", "Đã hết hạn").
   - Ánh xạ mã ngôn ngữ giảng dạy ("en", "fr", "ja", "ko", "zh", "vi").

2. **PricingTests**:
   - Tính toán học phí theo khung giờ (1 giờ, 90 phút, 45 phút lẻ).
   - Quy tắc làm tròn `MidpointRounding.AwayFromZero`.

3. **UploadStoreTests**:
   - Xác thực tệp tải lên: kiểm tra kích thước (rỗng hoặc > 5MB bị từ chối).
   - Xác thực Magic bytes (header) cho tệp JPG/JPEG (`FF D8 FF`), PNG (`137 80 78 71 13 10 26 10`), PDF (`%PDF-`).
   - Kiểm tra chặn tệp thực thi (.exe) giả mạo.
   - Kiểm tra an toàn bảo mật: phòng chống tấn công Path Traversal (`PathFor`).

4. **BookingValidationTests**:
   - Giá trị khởi tạo mặc định của `Booking`, `AvailabilitySlot`, `BookingEmail`.
   - Kiểm tra logic phát hiện chồng lấn thời gian (overlap detection) của khung giờ.
