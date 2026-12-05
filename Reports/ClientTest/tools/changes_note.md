
## Thay đổi của bộ test sau lần chạy đầu (minh bạch)

Chỉ có **cách tìm/thao tác đối tượng** và **hai tiêu chí** được chỉnh; không có ca nào đổi từ "không đạt" sang "đạt" bằng cách hạ kỳ vọng về hành vi của game. Mọi thay đổi dưới đây đều kèm lý do.

| # | Ca | Thay đổi | Lý do |
|---|---|---|---|
| 1 | Hầu hết các ca | `Kit.Panel<T>()` tìm thêm panel đặt sẵn trong scene | `OpenPanel` ở màn menu đầu tiên nằm trong scene nhưng chưa được đăng ký vào `HUDSystem.panels` (danh sách trống) nên bộ test coi như không có menu. Đây là lỗi **của bộ test**, không tính là lỗi game. |
| 2 | Mọi ca có chụp ảnh | Chụp bằng `ScreenCapture.CaptureScreenshot` thay `WaitForEndOfFrame` | Ở batchmode `WaitForEndOfFrame` không bao giờ chạy làm treo ca (lỗi của bộ test); ảnh chụp chạy trong cửa sổ Editor thật. |
| 3 | TC-COMB-01 | So Δquest với Δmass (không so Δstage khi đã sang phase 2); tắt nút Consume cho riêng ca này | Bộ đếm `CollectStardust` của stage bị đặt lại mỗi khi sang phase mới. Nút Consume của bot v2 cũng cộng khối lượng nên phá tiền điều kiện "chưa có nguồn khối lượng khác". Kiểm tra cốt lõi (mỗi mảnh đếm đúng một lần vào quest và khối lượng) giữ nguyên. |
| 4 | TC-UPG-04 | Cấp tối đa kỳ vọng = số mốc giá + 1 (Lv6) thay vì Lv5 | Cấp bắt đầu từ 1 và có 5 mốc giá nâng cấp (`maxLv = 5` là số sao mở được = level − 1, xem `UpgradeCard.cs`). Kỳ vọng ban đầu của tôi sai. Kiểm tra "ở cấp tối đa bấm thêm không đổi level/tiền" giữ nguyên. |
| 5 | TC-DISP-02 | Bỏ qua Image có material riêng (không phải ô trắng thuần) | Ảnh chụp bản đồ cho thấy `Cloud` (1920×2500, màu trắng không sprite) không hiện thành ô trắng; nó dùng material/shader riêng. Bộ dò chỉ nhắm "khối trắng thuần". |
| 6 | TC-AUDIO-04 | Ca thắng chạy trong một ván riêng | Lần đầu bot đã chết trước khi gọi `Win` nên không phát được `Victory`. |
| 7 | TC-PLAY-Lxx, TC-COMB-07..11, TC-AUDIO-03, TC-PERF-02, TC-REG-A, TC-REG-C, TC-PLAY-E2E | Kết quả suy ra từ các lần bot chơi (bước xử lý kết quả) | Các ca này cần dữ liệu cả trận, không đo được trong một ca ngắn. |
| 8 | Bot | Bot v1 → v2: bấm nút **Consume** (qua nút UI thật) khi máu dưới 55% | Bot v1 không bao giờ hồi máu nên thua trong ~1 phút ở mọi level (xem `Reports/ClientTest/history/bot_v1/`). Người chơi thật dùng nút này. Số liệu v1 giữ nguyên trong lịch sử, không bị thay thế. |

Quy tắc áp dụng cho TC-PLAY-Lxx: "Đạt khi ít nhất 1/2 lần thắng **và** không exception". Kết quả cuối dùng bot v2, hai lần chạy chính thức mỗi level (lần 1 và lần 2). L1 lần 3 (bot v1, có đo nguồn sát thương) là lần chạy bổ sung, không thay thế.

| 9 | TC-BUILD-01/02, TC-PLAY-Lxx (không đổi) | Sau 6 commit sửa của phiên sửa (6a51caed…fe115e94, ba305afa), các ca đã chạy lại: BUILD-01/02 từ "Không đạt/Bị chặn" thành "Đạt" vì code đã đổi (build thành công, chạy 125 s không lỗi); SET-04, COMB-15, QUEST-05, STATE-03, PAUSE-01, PAUSE-03 thành "Đạt". | Kỳ vọng **không đổi**; chỉ kết quả của game đổi sau khi sửa lỗi. TC-PLAY-Lxx giữ nguyên kết quả của hai lần chạy chính thức trước khi sửa (exception BUG-05); các lần chạy sau sửa nằm ở `results/regression_fixes/`. Kết quả cũ giữ trong mục 3.1/14 của báo cáo và lịch sử git. |
