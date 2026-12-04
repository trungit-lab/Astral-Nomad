# Ma trận truy vết yêu cầu × test case

| Yêu cầu | Nội dung rút gọn | Test case | Kết quả | Bao phủ |
|---|---|---|---|---|
| R01 | Game khởi động vào scene Main không phát sinh exception và ở trạng thá… | TC-BOOT-01 | 0/1 đã chạy | Có ca |
| R02 | Với save mới, game tạo file save với giá trị mặc định (mapIndex 0, lev… | TC-BOOT-02 | 0/1 đã chạy | Có ca |
| R03 | Tutorial (TutorialStageSystem/TutorialLogic) chạy từ save mới và đi hế… | TC-TUT-02 | 0/1 đã chạy | Có ca |
| R04 | Cờ isIgnoreTutorial của StageSystem quyết định tutorial có chạy hay kh… | TC-TUT-01 | 0/1 đã chạy | Có ca |
| R05 | OpenPanel có 4 nút (Play, Quest, Achievement, Upgrade) hoạt động; Play… | TC-MENU-01, TC-MENU-02, TC-MENU-03, TC-MENU-04 | 0/4 đã chạy | Có ca |
| R06 | Nút Upgrade bị khoá và báo NotifyPanel khi chưa qua level 3 của Galaxy… | TC-MENU-05, TC-MENU-06 | 0/2 đã chạy | Có ca |
| R07 | MapPanel hiển thị 3 chapter; chỉ chapter đã mở khoá mới chọn được; Nex… | TC-MENU-07, TC-MAP-01, TC-MAP-02 | 0/3 đã chạy | Có ca |
| R08 | Level bị khoá (chỉ số > level đã mở) không bấm vào được; level đã mở b… | TC-MAP-03, TC-MAP-04 | 0/2 đã chạy | Có ca |
| R09 | Bấm level n nạp đúng bộ stage DataStage-n (n vượt danh sách thì dùng b… | TC-MAP-06, TC-REG-E | 0/2 đã chạy | Có ca |
| R10 | Boss theo level chapter 1: MiniBoss 1 ở level 1–4, MiniBoss 2 ở level … | TC-MAP-05 | 0/1 đã chạy | Có ca |
| R11 | Thắng level n mở level n+1 (không bao giờ hạ tiến độ); thua không mở; … | TC-MAP-07, TC-MAP-08, TC-MAP-09, TC-MAP-10, TC-PLAY-E2E | 0/5 đã chạy | Có ca |
| R12 | Vòng đời trạng thái game: Menu → InGame → Pause → InGame → Win/GameOve… | TC-STATE-01, TC-STATE-02, TC-STATE-03, TC-STATE-04, TC-STATE-05, TC-STATE-06, TC-STATE-07, TC-STATE-08, TC-STATE-09 | 0/9 đã chạy | Có ca |
| R13 | Chuyển trạng thái bất thường (Pause rồi thoát, thua khi bảng Level Up … | TC-STATE-10, TC-STATE-11, TC-STATE-12 | 0/3 đã chạy | Có ca |
| R14 | Phase trong stage chuyển đúng mốc thời gian dữ liệu; phase boss ở 150–… | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-REG-C | 0/12 đã chạy | Có ca |
| R15 | Boss xuất hiện đúng một lần ở phase cuối, có cutscene và arena, thanh … | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-COMB-10, TC-REG-A | 0/13 đã chạy | Có ca |
| R16 | Boss giết được: HP về 0 tăng KillBoss và kết thúc trận bằng Thắng; HP … | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-COMB-13 | 0/12 đã chạy | Có ca |
| R17 | Boss vào pha nổi giận khi HP hiện tại ≤ 50% HP gốc (khoảng nghỉ chiêu … | TC-COMB-12, TC-REG-D | 0/2 đã chạy | Có ca |
| R18 | Boss dùng kỹ năng; Solar Eater bắn tia laser; vùng nguy hiểm (Fx_Dange… | TC-COMB-09, TC-COMB-11 | 0/2 đã chạy | Có ca |
| R19 | Người chơi di chuyển bằng joystick theo đúng đường input; tốc độ không… | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10 | 0/10 đã chạy | Có ca |
| R20 | Nhặt Stardust cộng khối lượng và bộ đếm quest/stage đúng một lần mỗi m… | TC-COMB-01 | 0/1 đã chạy | Có ca |
| R21 | Ngưỡng khối lượng lên cấp Star: 250 / 750 / 1500 / 3000; lên cấp đổi c… | TC-COMB-02, TC-COMB-03, TC-REG-D | 0/3 đã chạy | Có ca |
| R22 | Lên cấp mở bảng Level Up (timeScale 0), chọn thẻ áp buff, game tiếp tụ… | TC-COMB-04, TC-COMB-05, TC-COMB-06 | 0/3 đã chạy | Có ca |
| R23 | Vệ tinh (planet/meteor) liên kết quỹ đạo quanh Star, bị giới hạn bởi T… | TC-COMB-07, TC-COMB-08 | 0/2 đã chạy | Có ca |
| R24 | Thắng hiện WinPanel và cộng thưởng = khối lượng/10; thua hiện LosePane… | TC-STATE-04, TC-STATE-05, TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-COMB-14, TC-COMB-15, TC-COMB-17 | 0/16 đã chạy | Có ca |
| R25 | Các nút trên WinPanel/LosePanel hiển thị và dùng được (Replay, Map, Ne… | TC-STATE-06, TC-STATE-07, TC-STATE-08, TC-STATE-09, TC-COMB-16 | 0/5 đã chạy | Có ca |
| R26 | Tạm dừng dừng thời gian game; Tiếp tục khôi phục trạng thái InGame, ti… | TC-STATE-03, TC-PAUSE-01, TC-PAUSE-03 | 0/3 đã chạy | Có ca |
| R27 | Sau nhiều lần Tạm dừng/Tiếp tục boss vẫn ra đúng giờ theo gameTimer. | TC-PAUSE-02 | 0/1 đã chạy | Có ca |
| R28 | Mua nâng cấp trừ đúng tiền, tăng level; thiếu tiền hoặc đã tối đa thì … | TC-UPG-01, TC-UPG-02, TC-UPG-03, TC-UPG-04 | 0/4 đã chạy | Có ca |
| R29 | Chỉ số nâng cấp có hiệu lực thật trong trận (tốc độ, số vệ tinh…). | TC-UPG-05 | 0/1 đã chạy | Có ca |
| R30 | Nhiệm vụ: tiến độ tăng khi chơi; chỉ nhận thưởng khi hoàn thành và chư… | TC-QUEST-01, TC-QUEST-02, TC-QUEST-03, TC-QUEST-04, TC-QUEST-06 | 0/5 đã chạy | Có ca |
| R31 | Nhiệm vụ ngày đặt lại khi sang ngày mới; trạng thái đã nhận được giữ q… | TC-QUEST-05 | 0/1 đã chạy | Có ca |
| R32 | Thành tựu hiển thị đủ danh sách, tiến độ cập nhật và được lưu. | TC-MENU-04, TC-ACH-01, TC-ACH-02 | 0/3 đã chạy | Có ca |
| R33 | Bật/tắt nhạc và SFX có hiệu lực ngay (mixer, nguồn phát) và được lưu q… | TC-SET-01, TC-SET-02, TC-SET-04 | 0/3 đã chạy | Có ca |
| R34 | Đổi ngôn ngữ (EN/ES) đổi Locale và được lưu qua lần mở lại. | TC-SET-03, TC-SET-04 | 0/2 đã chạy | Có ca |
| R35 | Tiến độ level, tiền, nâng cấp và nhiệm vụ được lưu và tải lại đúng; fi… | TC-SAVE-01, TC-SAVE-02, TC-SAVE-03, TC-SAVE-04, TC-SAVE-05 | 0/5 đã chạy | Có ca |
| R36 | Thoát giữa trận không làm hỏng save và không mở khoá level; tiến độ cũ… | TC-SAVE-06 | 0/1 đã chạy | Có ca |
| R37 | Có nhạc menu, nhạc trong trận, nhạc boss và các SFX (bắn, trúng, nổ, t… | TC-AUDIO-01, TC-AUDIO-02, TC-AUDIO-03, TC-AUDIO-04, TC-AUDIO-05 | 0/5 đã chạy | Có ca |
| R38 | Chữ TMP dùng đúng font (không rơi về font mặc định/thiếu); không có ản… | TC-DISP-01, TC-DISP-02, TC-DISP-03, TC-DISP-04, TC-DISP-05, TC-REG-F | 0/6 đã chạy | Có ca |
| R39 | Bản phát hành không để lộ nút/bảng Cheat cho người chơi. | TC-REL-01 | 0/1 đã chạy | Có ca |
| R40 | Firebase, Facebook, Analytics khi không có mạng không gây lỗi hoặc tre… | TC-REL-02 | 0/1 đã chạy | Có ca |
| R41 | Bản build Windows biên dịch được và chạy 2 phút không crash. | TC-BUILD-01, TC-BUILD-02 | 0/2 đã chạy | Có ca |
| R42 | Hiệu năng: thời gian frame trung bình ≤ 33 ms (≥ 30 fps) và frame tệ n… | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PERF-01, TC-PERF-02 | 0/12 đã chạy | Có ca |
| R43 | Các thay đổi A–F của phiên sửa (spawn boss an toàn, boss ở 180 s, chỉ … | TC-REG-A, TC-REG-B, TC-REG-C, TC-REG-D, TC-REG-E, TC-REG-F | 0/6 đã chạy | Có ca |

Bao phủ thiết kế: **43/43** yêu cầu có ít nhất một test case.

## Chi tiết kết quả theo yêu cầu

| Yêu cầu | Chi tiết |
|---|---|
| R01 | TC-BOOT-01=Chưa chạy |
| R02 | TC-BOOT-02=Chưa chạy |
| R03 | TC-TUT-02=Chưa chạy |
| R04 | TC-TUT-01=Chưa chạy |
| R05 | TC-MENU-01=Chưa chạy; TC-MENU-02=Chưa chạy; TC-MENU-03=Chưa chạy; TC-MENU-04=Chưa chạy |
| R06 | TC-MENU-05=Chưa chạy; TC-MENU-06=Chưa chạy |
| R07 | TC-MENU-07=Chưa chạy; TC-MAP-01=Chưa chạy; TC-MAP-02=Chưa chạy |
| R08 | TC-MAP-03=Chưa chạy; TC-MAP-04=Chưa chạy |
| R09 | TC-MAP-06=Chưa chạy; TC-REG-E=Chưa chạy |
| R10 | TC-MAP-05=Chưa chạy |
| R11 | TC-MAP-07=Chưa chạy; TC-MAP-08=Chưa chạy; TC-MAP-09=Chưa chạy; TC-MAP-10=Chưa chạy; TC-PLAY-E2E=Chưa chạy |
| R12 | TC-STATE-01=Chưa chạy; TC-STATE-02=Chưa chạy; TC-STATE-03=Chưa chạy; TC-STATE-04=Chưa chạy; TC-STATE-05=Chưa chạy; TC-STATE-06=Chưa chạy; TC-STATE-07=Chưa chạy; TC-STATE-08=Chưa chạy; TC-STATE-09=Chưa chạy |
| R13 | TC-STATE-10=Chưa chạy; TC-STATE-11=Chưa chạy; TC-STATE-12=Chưa chạy |
| R14 | TC-PLAY-L01=Chưa chạy; TC-PLAY-L02=Chưa chạy; TC-PLAY-L03=Chưa chạy; TC-PLAY-L04=Chưa chạy; TC-PLAY-L05=Chưa chạy; TC-PLAY-L06=Chưa chạy; TC-PLAY-L07=Chưa chạy; TC-PLAY-L08=Chưa chạy; TC-PLAY-L09=Chưa chạy; TC-PLAY-L10=Chưa chạy; TC-PLAY-E2E=Chưa chạy; TC-REG-C=Chưa chạy |
| R15 | TC-PLAY-L01=Chưa chạy; TC-PLAY-L02=Chưa chạy; TC-PLAY-L03=Chưa chạy; TC-PLAY-L04=Chưa chạy; TC-PLAY-L05=Chưa chạy; TC-PLAY-L06=Chưa chạy; TC-PLAY-L07=Chưa chạy; TC-PLAY-L08=Chưa chạy; TC-PLAY-L09=Chưa chạy; TC-PLAY-L10=Chưa chạy; TC-PLAY-E2E=Chưa chạy; TC-COMB-10=Chưa chạy; TC-REG-A=Chưa chạy |
| R16 | TC-PLAY-L01=Chưa chạy; TC-PLAY-L02=Chưa chạy; TC-PLAY-L03=Chưa chạy; TC-PLAY-L04=Chưa chạy; TC-PLAY-L05=Chưa chạy; TC-PLAY-L06=Chưa chạy; TC-PLAY-L07=Chưa chạy; TC-PLAY-L08=Chưa chạy; TC-PLAY-L09=Chưa chạy; TC-PLAY-L10=Chưa chạy; TC-PLAY-E2E=Chưa chạy; TC-COMB-13=Chưa chạy |
| R17 | TC-COMB-12=Chưa chạy; TC-REG-D=Chưa chạy |
| R18 | TC-COMB-09=Chưa chạy; TC-COMB-11=Chưa chạy |
| R19 | TC-PLAY-L01=Chưa chạy; TC-PLAY-L02=Chưa chạy; TC-PLAY-L03=Chưa chạy; TC-PLAY-L04=Chưa chạy; TC-PLAY-L05=Chưa chạy; TC-PLAY-L06=Chưa chạy; TC-PLAY-L07=Chưa chạy; TC-PLAY-L08=Chưa chạy; TC-PLAY-L09=Chưa chạy; TC-PLAY-L10=Chưa chạy |
| R20 | TC-COMB-01=Chưa chạy |
| R21 | TC-COMB-02=Chưa chạy; TC-COMB-03=Chưa chạy; TC-REG-D=Chưa chạy |
| R22 | TC-COMB-04=Chưa chạy; TC-COMB-05=Chưa chạy; TC-COMB-06=Chưa chạy |
| R23 | TC-COMB-07=Chưa chạy; TC-COMB-08=Chưa chạy |
| R24 | TC-STATE-04=Chưa chạy; TC-STATE-05=Chưa chạy; TC-PLAY-L01=Chưa chạy; TC-PLAY-L02=Chưa chạy; TC-PLAY-L03=Chưa chạy; TC-PLAY-L04=Chưa chạy; TC-PLAY-L05=Chưa chạy; TC-PLAY-L06=Chưa chạy; TC-PLAY-L07=Chưa chạy; TC-PLAY-L08=Chưa chạy; TC-PLAY-L09=Chưa chạy; TC-PLAY-L10=Chưa chạy; TC-PLAY-E2E=Chưa chạy; TC-COMB-14=Chưa chạy; TC-COMB-15=Chưa chạy; TC-COMB-17=Chưa chạy |
| R25 | TC-STATE-06=Chưa chạy; TC-STATE-07=Chưa chạy; TC-STATE-08=Chưa chạy; TC-STATE-09=Chưa chạy; TC-COMB-16=Chưa chạy |
| R26 | TC-STATE-03=Chưa chạy; TC-PAUSE-01=Chưa chạy; TC-PAUSE-03=Chưa chạy |
| R27 | TC-PAUSE-02=Chưa chạy |
| R28 | TC-UPG-01=Chưa chạy; TC-UPG-02=Chưa chạy; TC-UPG-03=Chưa chạy; TC-UPG-04=Chưa chạy |
| R29 | TC-UPG-05=Chưa chạy |
| R30 | TC-QUEST-01=Chưa chạy; TC-QUEST-02=Chưa chạy; TC-QUEST-03=Chưa chạy; TC-QUEST-04=Chưa chạy; TC-QUEST-06=Chưa chạy |
| R31 | TC-QUEST-05=Chưa chạy |
| R32 | TC-MENU-04=Chưa chạy; TC-ACH-01=Chưa chạy; TC-ACH-02=Chưa chạy |
| R33 | TC-SET-01=Chưa chạy; TC-SET-02=Chưa chạy; TC-SET-04=Chưa chạy |
| R34 | TC-SET-03=Chưa chạy; TC-SET-04=Chưa chạy |
| R35 | TC-SAVE-01=Chưa chạy; TC-SAVE-02=Chưa chạy; TC-SAVE-03=Chưa chạy; TC-SAVE-04=Chưa chạy; TC-SAVE-05=Chưa chạy |
| R36 | TC-SAVE-06=Chưa chạy |
| R37 | TC-AUDIO-01=Chưa chạy; TC-AUDIO-02=Chưa chạy; TC-AUDIO-03=Chưa chạy; TC-AUDIO-04=Chưa chạy; TC-AUDIO-05=Chưa chạy |
| R38 | TC-DISP-01=Chưa chạy; TC-DISP-02=Chưa chạy; TC-DISP-03=Chưa chạy; TC-DISP-04=Chưa chạy; TC-DISP-05=Chưa chạy; TC-REG-F=Chưa chạy |
| R39 | TC-REL-01=Chưa chạy |
| R40 | TC-REL-02=Chưa chạy |
| R41 | TC-BUILD-01=Chưa chạy; TC-BUILD-02=Chưa chạy |
| R42 | TC-PLAY-L01=Chưa chạy; TC-PLAY-L02=Chưa chạy; TC-PLAY-L03=Chưa chạy; TC-PLAY-L04=Chưa chạy; TC-PLAY-L05=Chưa chạy; TC-PLAY-L06=Chưa chạy; TC-PLAY-L07=Chưa chạy; TC-PLAY-L08=Chưa chạy; TC-PLAY-L09=Chưa chạy; TC-PLAY-L10=Chưa chạy; TC-PERF-01=Chưa chạy; TC-PERF-02=Chưa chạy |
| R43 | TC-REG-A=Chưa chạy; TC-REG-B=Chưa chạy; TC-REG-C=Chưa chạy; TC-REG-D=Chưa chạy; TC-REG-E=Chưa chạy; TC-REG-F=Chưa chạy |
