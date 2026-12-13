# Danh sách yêu cầu và chức năng (R01–R43)

Rút từ 13 nhóm chức năng trong brief và từ code (đường dẫn nguồn ở `TestPlan.md`). Mỗi yêu cầu là một câu kiểm chứng được.

| Mã | Nhóm | Yêu cầu |
|---|---|---|
| R01 | Khởi động | Game khởi động vào scene Main không phát sinh exception và ở trạng thái Menu với OpenPanel hiển thị. |
| R02 | Khởi động | Với save mới, game tạo file save với giá trị mặc định (mapIndex 0, level 0, mọi nâng cấp Lv1, tiền 0). |
| R03 | Tutorial | Tutorial (TutorialStageSystem/TutorialLogic) chạy từ save mới và đi hết các bước tới cuối khi không bị bỏ qua. |
| R04 | Tutorial | Cờ isIgnoreTutorial của StageSystem quyết định tutorial có chạy hay không; hành vi thực tế phải nhất quán với cờ. |
| R05 | Menu chính | OpenPanel có 4 nút (Play, Quest, Achievement, Upgrade) hoạt động; Play mở MapPanel khi không ở tutorial. |
| R06 | Menu chính | Nút Upgrade bị khoá và báo NotifyPanel khi chưa qua level 3 của Galaxy 1; mở được từ level 3 trở đi. |
| R07 | Chọn chapter / level | MapPanel hiển thị 3 chapter; chỉ chapter đã mở khoá mới chọn được; Next/Prev chuyển chapter; Back về OpenPanel. |
| R08 | Chọn chapter / level | Level bị khoá (chỉ số > level đã mở) không bấm vào được; level đã mở bấm được. |
| R09 | Chọn chapter / level | Bấm level n nạp đúng bộ stage DataStage-n (n vượt danh sách thì dùng bộ cuối, không ném lỗi). |
| R10 | Chọn chapter / level | Boss theo level chapter 1: MiniBoss 1 ở level 1–4, MiniBoss 2 ở level 5–9, Solar Eater ở level 10. |
| R11 | Chọn chapter / level | Thắng level n mở level n+1 (không bao giờ hạ tiến độ); thua không mở; thắng level cuối mở chapter kế. |
| R12 | Chuyển trạng thái | Vòng đời trạng thái game: Menu → InGame → Pause → InGame → Win/GameOver → Menu; mỗi chuyển hợp lệ cho trạng thái và timeScale đúng. |
| R13 | Chuyển trạng thái | Chuyển trạng thái bất thường (Pause rồi thoát, thua khi bảng Level Up đang mở) không làm game kẹt hay lỗi. |
| R14 | Trong trận | Phase trong stage chuyển đúng mốc thời gian dữ liệu; phase boss ở 150–180 s đồng hồ trận. |
| R15 | Trong trận | Boss xuất hiện đúng một lần ở phase cuối, có cutscene và arena, thanh máu boss hiển thị. |
| R16 | Trong trận | Boss giết được: HP về 0 tăng KillBoss và kết thúc trận bằng Thắng; HP > 0 thì chưa thắng. |
| R17 | Trong trận | Boss vào pha nổi giận khi HP hiện tại ≤ 50% HP gốc (khoảng nghỉ chiêu giảm một nửa). |
| R18 | Trong trận | Boss dùng kỹ năng; Solar Eater bắn tia laser; vùng nguy hiểm (Fx_DangerZone) hiển thị cảnh báo. |
| R19 | Trong trận | Người chơi di chuyển bằng joystick theo đúng đường input; tốc độ không vượt maxSpeed. |
| R20 | Trong trận | Nhặt Stardust cộng khối lượng và bộ đếm quest/stage đúng một lần mỗi mảnh. |
| R21 | Trong trận | Ngưỡng khối lượng lên cấp Star: 250 / 750 / 1500 / 3000; lên cấp đổi chỉ số và sprite. |
| R22 | Trong trận | Lên cấp mở bảng Level Up (timeScale 0), chọn thẻ áp buff, game tiếp tục; không có ô trắng Image1. |
| R23 | Trong trận | Vệ tinh (planet/meteor) liên kết quỹ đạo quanh Star, bị giới hạn bởi TotalUnit; tàu alien sinh ra và bị hạ được. |
| R24 | Trong trận | Thắng hiện WinPanel và cộng thưởng = khối lượng/10; thua hiện LosePanel và cộng thưởng = khối lượng/20 đúng một lần. |
| R25 | Trong trận | Các nút trên WinPanel/LosePanel hiển thị và dùng được (Replay, Map, Next). |
| R26 | Tạm dừng / Tiếp tục | Tạm dừng dừng thời gian game; Tiếp tục khôi phục trạng thái InGame, timeScale ≥ 1, gameTimer chạy tiếp. |
| R27 | Tạm dừng / Tiếp tục | Sau nhiều lần Tạm dừng/Tiếp tục boss vẫn ra đúng giờ theo gameTimer. |
| R28 | Nâng cấp vĩnh viễn | Mua nâng cấp trừ đúng tiền, tăng level; thiếu tiền hoặc đã tối đa thì không mua được; 9 loại thẻ đều chạy. |
| R29 | Nâng cấp vĩnh viễn | Chỉ số nâng cấp có hiệu lực thật trong trận (tốc độ, số vệ tinh…). |
| R30 | Nhiệm vụ | Nhiệm vụ: tiến độ tăng khi chơi; chỉ nhận thưởng khi hoàn thành và chưa nhận; không nhận hai lần. |
| R31 | Nhiệm vụ | Nhiệm vụ ngày đặt lại khi sang ngày mới; trạng thái đã nhận được giữ qua lần mở lại. |
| R32 | Thành tựu | Thành tựu hiển thị đủ danh sách, tiến độ cập nhật và được lưu. |
| R33 | Cài đặt | Bật/tắt nhạc và SFX có hiệu lực ngay (mixer, nguồn phát) và được lưu qua lần mở lại. |
| R34 | Cài đặt | Đổi ngôn ngữ (EN/ES) đổi Locale và được lưu qua lần mở lại. |
| R35 | Lưu / Tải | Tiến độ level, tiền, nâng cấp và nhiệm vụ được lưu và tải lại đúng; file save hỏng/thiếu không làm crash. |
| R36 | Lưu / Tải | Thoát giữa trận không làm hỏng save và không mở khoá level; tiến độ cũ vẫn còn. |
| R37 | Âm thanh | Có nhạc menu, nhạc trong trận, nhạc boss và các SFX (bắn, trúng, nổ, thắng, thua); mọi tên âm thanh khai báo đều có clip. |
| R38 | Hiển thị | Chữ TMP dùng đúng font (không rơi về font mặc định/thiếu); không có ảnh ô trắng hoặc ô hồng ở các màn hình chính. |
| R39 | Bản phát hành | Bản phát hành không để lộ nút/bảng Cheat cho người chơi. |
| R40 | Bản phát hành | Firebase, Facebook, Analytics khi không có mạng không gây lỗi hoặc treo game. |
| R41 | Build Windows | Bản build Windows biên dịch được và chạy 2 phút không crash. |
| R42 | Hiệu năng | Hiệu năng: thời gian frame trung bình ≤ 33 ms (≥ 30 fps) và frame tệ nhất không gây đứng quá 200 ms trong trận. |
| R43 | Hồi quy A–F | Các thay đổi A–F của phiên sửa (spawn boss an toàn, boss ở 180 s, chỉ số đã cân, 10 bộ stage, .meta và font) có hiệu lực và không gây lỗi mới. |
