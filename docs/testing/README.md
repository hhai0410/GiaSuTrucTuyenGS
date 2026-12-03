# Kiểm thử và minh chứng dự án GS

Đây là báo cáo tổng hợp từ các biên bản Sprint đã có, không phải kết quả chạy lại trong lần dọn tài liệu. [README chính](../../README.md) quản lý cách chạy và tiến độ; [báo cáo test case chi tiết](TEST_CASES_AND_EXECUTION_REPORT.md) được giữ riêng để nhóm tiếp tục cập nhật.

## Cách đọc các số liệu

| Mốc ghi nhận | Phạm vi và kết quả |
| --- | --- |
| 29/10/2026, Sprint 1 ban đầu | 14/14 ca lõi đạt; sau bổ sung SMTP là 21/21 đạt |
| 14/11/2026, Sprint 2 | 38/38 ca tích hợp đạt khi bật SQL Server, không bỏ qua; gồm hồi quy Sprint 1 |
| 15/11/2026, báo cáo test case mới | Báo cáo ghi 73 ca tổng cộng, 71 đạt, 0 thất bại, 2 SQL Server bỏ qua; gồm Unit Test và Integration Test |

Các con số khác nhau do thời điểm, phạm vi và cấu hình chạy. Dòng 15/11 dẫn theo báo cáo nhóm đang cập nhật, chưa được chạy lại để xác nhận trong đợt sắp xếp này. Hai ca SQL Server bỏ qua không có nghĩa chúng thất bại hoặc đã được kiểm chứng ở lượt đó.

<a id="sprint-1"></a>

## Sprint 1 — lịch sử kiểm chứng

- Build web/test thành công bằng .NET SDK 10.0.403. Migration InitialSprintOne đã áp dụng tại SQL Server Express của nhóm.
- HTTP thật qua SQL Server/HTTPS: đăng ký Tutor → xác nhận → đăng nhập → upload → khách nhận 404 khi hồ sơ Pending → admin duyệt → khách nhận 200 khi Approved.
- Seed ba vai trò và môn học; mật khẩu admin local được tạo ngẫu nhiên, không lưu trong mã.
- Kiểm tra gói NuGet lúc thực hiện không ghi nhận gói dễ tổn thương; kết quả này chỉ có giá trị tại thời điểm kiểm tra.
- Các ca tự động bao phủ đăng ký, hash mật khẩu, đăng nhập/khóa tài khoản, token reset, cookie/CSRF/phân quyền, upload, học phí, XSS và luồng kiểm duyệt. Danh sách hồi quy được gộp vào bảng Sprint 2 bên dưới, tránh lặp bảng 14 ca.
- Phần SMTP kiểm tra địa chỉ gửi, host/port, mật khẩu, TLS, che mật khẩu trong chẩn đoán, chặn Pickup ngoài Development và từ chối mode sai trước khi kết nối. Script Windows PowerShell 5.1 đã được sửa UTF-8 BOM và thử credential DPAPI bằng dữ liệu giả.
- Gmail 587 STARTTLS và 465 SSL/TLS đã kết nối, không bỏ kiểm tra chứng chỉ. Lỗi 5.7.9 đã được xử lý bằng mật khẩu ứng dụng hợp lệ; người nhận xác nhận thư thử đã đến.
- Test tích hợp Sprint 1 dùng SQLite in-memory, HTTP TestServer và email giả lập; kiểm chứng SQL Server thật là một lượt bổ sung, không suy ra mọi ca lỗi đã chạy trên cả hai provider.
- TRX cục bộ (Git bỏ qua): `tests/GiaSuOnline.IntegrationTests/TestResults/sprint1-final.trx` và `sprint1-smtp.trx`.

### Nghiệm thu email nghiệp vụ thật


Người dùng đã cho phép tạo riêng một tài khoản Tutor thử bằng Gmail alias của hộp nhận để không đổi tài khoản GS hiện có. Toàn bộ thao tác chạy trên SQL Server của dự án và SMTP Gmail thật.

| Kiểm chứng | Kết quả |
| --- | --- |
| Email xác nhận đăng ký | Người nhận đã mở link và thấy xác nhận thành công |
| Đăng nhập sau xác nhận | HTTP thực đăng nhập thành công |
| Upload hồ sơ, quyền hiển thị | Lưu được; khách nhận 404 khi Pending |
| Admin duyệt | Cập nhật thành công; khách nhận 200 khi Approved |
| Email kết quả duyệt | Người nhận xác nhận đã nhận |
| Email đặt lại mật khẩu | Người nhận mở link, đặt mật khẩu mới và xác nhận đăng nhập thành công |

Mật khẩu và token không được ghi trong bằng chứng. Tệp [kết quả đã loại thông tin nhạy cảm](../evidence/sprint-01/smtp-check.json) lưu các trạng thái kiểm chứng, phân biệt phần HTTP tự động với phần người dùng xác nhận. Các email này dùng chính AccountController/ProfilesController và EmailSender của ứng dụng, không chỉ gửi một thư độc lập.


## Kịch bản thủ công để tái hiện/nghiệm thu

Bảng dưới là checklist thao tác và kỳ vọng, không mặc định tất cả đã được nghiệm thu. MAN01 có bằng chứng Gmail thật ở trên; các mục khác cần ghi nhận kết quả khi nhóm thực hiện. Ảnh Sprint 2 kiểm tra các màn hình tìm kiếm/lịch, không thay thế kiểm tra form hồ sơ MAN04.


| Mã | Thao tác | Kỳ vọng |
| --- | --- | --- |
| MAN01 | Đăng ký Tutor, xác nhận email thật sau khi bật SMTP | Email đến hộp thư; xác nhận xong đăng nhập được |
| MAN02 | Nhập sai mật khẩu 5 lần, thử lại sau 15 phút | Khóa tạm; hết thời gian được thử lại |
| MAN03 | Yêu cầu reset rồi chờ quá 30 phút | Link hết hạn; yêu cầu link mới được |
| MAN04 | Form hồ sơ ở điện thoại và desktop, dùng bàn phím | Không tràn; stepper, lỗi và ảnh xem trước rõ ràng |
| MAN05 | Tệp thực JPG/PNG/PDF; sai đuôi, giả mạo, quá 5 MB | Tệp hợp lệ được lưu; trường hợp sai bị từ chối |
| MAN06 | Mở chứng chỉ bằng tài khoản khác | Chủ hồ sơ/Admin được tải; người khác bị chặn |
| MAN07 | Admin mở hồ sơ, Tutor sửa ở tab khác, Admin duyệt phiên bản cũ | Nhận xung đột; không duyệt nhầm nội dung mới |
| MAN08 | Từ chối thiếu lý do rồi từ chối hợp lệ, gửi lại và duyệt | Thiếu lý do bị chặn; trạng thái/email đúng |
| MAN09 | Sửa hồ sơ đã duyệt | Pending trở lại; khách nhận 404 |
| MAN10 | HTTP→HTTPS trên trình duyệt thực; thử Production tại môi trường phù hợp | Redirect HTTPS; HSTS trên host triển khai, cookie an toàn |


<a id="sprint-2"></a>

## Sprint 2 — kiểm chứng ngày 14/11/2026

Ngày kiểm chứng: 14/11/2026 (UTC+7). Nguồn yêu cầu: workbook của nhóm, sheet Sprint backlog 2/Product Backlog. Trạng thái từng task được theo dõi duy nhất tại [README](../../README.md#sprint2).

### Kết quả

- Build: 0 lỗi, 0 cảnh báo. Hồi quy: 38/38 đạt, 0 bỏ qua khi bật SQL Server.
- SQL Server thật: tranh cùng slot chỉ một booking/email yêu cầu được tạo; thêm slot chồng lấn đồng thời chỉ một thành công; xác nhận không thắng được expiry sau hạn.
- Migration từ schema Sprint 1 được kiểm thử giữ hồ sơ/slot; migration mới đã áp dụng vào GiaSuOnlineGS.
- HTTP thật trên GiaSuOnlineGS_Demo: đăng ký và xác nhận Pickup, duyệt hồ sơ, thêm lịch, chặn chồng lấn, chọn tuần, tạo booking, xác nhận, chặn sửa slot đã đặt và chặn gửi lại form.
- Tác vụ nền đã xử lý 2/2 email demo qua Pickup, 0 chờ. Không gửi email ngoài trong lần thử Sprint 2.
- Trình duyệt: tìm kiếm/lịch tuần desktop và mobile 390×844, không tràn ngang toàn trang; trạng thái Đã xác nhận hiển thị đúng; không thấy lỗi console trong các màn hình đã kiểm tra.

### Tốc độ tìm kiếm

- SQL lần đầu 537.5 ms; warm max 20.7 ms.
- HTTP max 445.8 ms trong 6 lượt lọc trên 500 hồ sơ, mục tiêu ≤ 2.000 ms.
- Phép đo cục bộ, không phải kết quả load test. Data seed và đánh giá là giả, chỉ ở database demo.

### Danh sách kiểm thử tự động

| Trường hợp | Kết quả |
| --- | --- |
| GiaSuOnline.IntegrationTests.EmailTests.InvalidConfigurationRejectedBeforeConnection(key: "Email:From", value: "invalid") | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.ExpirationAt24HoursReleasesSlotOnceAndRejectsLateConfirmation | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.WeeklyCalendarAndEventsAreOwnerScopedAndUtc | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.SecurityBlocksCsrfRoleEscalationAndRedirectsHttp | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.ExpiredResetTokenRejected | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.Search500ProfilesHasStableTenItemPagesAndSorts | Passed |
| GiaSuOnline.IntegrationTests.EmailTests.InvalidConfigurationRejectedBeforeConnection(key: "Email:Host", value: "https://smtp.gmail.com") | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.SqlServerMigrationPreservesSprintOneProfilesAndExistingSlots | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.LogoutRevokesCopiedCookieAndPostRequired | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.TwoStudentsCompeteForOneSlotOnSeparateSqliteConnections | Passed |
| GiaSuOnline.IntegrationTests.EmailTests.MisspelledModeDoesNotSendOverNetwork | Passed |
| GiaSuOnline.IntegrationTests.EmailTests.InvalidConfigurationRejectedBeforeConnection(key: "Email:Password", value: "") | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.PendingTutorCannotCreateSlots | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.ChangedProfileOrSlotAndPastSlotCannotBeBooked | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.RegistrationHashesPasswordSeedsRolesAndSendsConfirmation | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.StartTimeBefore24HoursAlsoExpiresPendingRequest | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.RegistrationRejectsInvalidInputs(role: "Tutor", password: "short", email: "valid@example.test") | Passed |
| GiaSuOnline.IntegrationTests.EmailTests.GmailConfigurationRequiresTlsAndHidesPasswordInDiagnosticString | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.LockoutAfterFiveFailuresForFifteenMinutes | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.RejectReopensSlotAndRebookingPreservesHistory | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.InvalidUploadsRejected(name: "photo.png", oversized: True) | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.InvalidPriceRejectedAndSqlInputDoesNotChangeSchema | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.BookingSnapshotsPriceBlocksChangesAndCreatesOneEmail | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.RegistrationRejectsInvalidInputs(role: "Student", password: "abcdefgh", email: "invalid-email") | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.SlotCrudRejectsOverlapPastAndOtherOwnerAndConvertsUtc | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.InvalidUploadsRejected(name: "photo.jpg", oversized: False) | Passed |
| GiaSuOnline.IntegrationTests.EmailTests.PickupCannotBeUsedOutsideDevelopment | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.ResetTokenSingleUseAndInvalidatesOldPassword | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.HttpBookingFlowOwnershipRoleCsrfAndFriendlyDoubleSubmit | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.EmailFailureRetriesWithoutDuplicateBookingAndDispatcherDoesNotResendSent | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.RegistrationRejectsInvalidInputs(role: "Admin", password: "abcdefgh", email: "valid@example.test") | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.CombinedSearchLanguagePriceRatingAndPagination | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.SqlServerConcurrentBookingAndOverlappingSlots | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.InvalidUploadsRejected(name: "photo.exe", oversized: False) | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.ConfirmCannotBeProcessedTwiceAndSlotStaysReserved | Passed |
| GiaSuOnline.IntegrationTests.EmailTests.InvalidConfigurationRejectedBeforeConnection(key: "Email:Port", value: "70000") | Passed |
| GiaSuOnline.IntegrationTests.SprintOneTests.ProfileApprovalRejectionEditingPrivacyAndXssEndToEnd | Passed |
| GiaSuOnline.IntegrationTests.SprintTwoTests.ParallelEmailDispatchersClaimOnlyOneDelivery | Passed |

### Bằng chứng và giới hạn

- [Kết quả JSON đã loại mật khẩu/token](../evidence/sprint-02/verification.json).
- [Tìm kiếm desktop](../evidence/sprint-02/search-desktop.jpg), [mobile](../evidence/sprint-02/search-mobile.jpg), [lịch desktop](../evidence/sprint-02/calendar-desktop.jpg), [lịch mobile](../evidence/sprint-02/calendar-mobile.jpg), [booking đã xác nhận](../evidence/sprint-02/booking-confirmed.jpg).
- TRX đầy đủ trên máy: tests/GiaSuOnline.IntegrationTests/TestResults/sprint2-final.trx (Git bỏ qua).
- Chưa có review độc lập, buổi nghiệm thu nhóm hoặc tag phát hành chính thức. Không ghi nhận giờ công thực tế hoặc thay đổi workbook của người dùng.
- Lịch tự hết hạn cần web đang chạy; job mỗi 30 giây và xử lý bù khi khởi động. Bảo vệ hạn xác nhận được áp dụng ngay trong transaction, không chỉ chờ job.
- Outbox chống nhiều worker cùng nhận một thư; trường hợp crash sau SMTP nhận nhưng trước ghi SentAt vẫn có thể gửi lại.

## Giới hạn chung

- Chưa ghi nhận review độc lập, buổi nghiệm thu nhóm hay triển khai Production. HSTS cần được kiểm tra trên host triển khai thực tế.
- Lượt đầu Sprint 1 từng bị chặn kiểm tra trực quan do chứng chỉ localhost; Sprint 2 đã có ảnh desktop/mobile cho tìm kiếm và lịch. Chưa có bộ kiểm thử trình duyệt tự động hoàn chỉnh cho mọi form/luồng.
- Kiểm tra bảo mật hiện có là các ca cơ bản, không phải kiểm toán hoặc kiểm thử thâm nhập đầy đủ.
- Không lưu mật khẩu/token/email riêng tư trong minh chứng. Kết quả gửi Gmail thật Sprint 1 khác với email Pickup của lượt demo Sprint 2.
