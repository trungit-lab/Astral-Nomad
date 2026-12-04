# Ma trận truy vết yêu cầu × test case

| Yêu cầu | Nội dung rút gọn | Test case | Kết quả | Bao phủ |
|---|---|---|---|---|
| R01 | Game khởi động vào scene Main không phát sinh exception và ở trạng thá… | TC-BOOT-01 | 1/1 đã chạy | Có ca |
| R02 | Với save mới, game tạo file save với giá trị mặc định (mapIndex 0, lev… | TC-BOOT-02 | 1/1 đã chạy | Có ca |
| R03 | Tutorial (TutorialStageSystem/TutorialLogic) chạy từ save mới và đi hế… | TC-TUT-02 | 1/1 đã chạy | Có ca |
| R04 | Cờ isIgnoreTutorial của StageSystem quyết định tutorial có chạy hay kh… | TC-TUT-01 | 1/1 đã chạy | Có ca |
| R05 | OpenPanel có 4 nút (Play, Quest, Achievement, Upgrade) hoạt động; Play… | TC-MENU-01, TC-MENU-02, TC-MENU-03, TC-MENU-04 | 4/4 đã chạy | Có ca |
| R06 | Nút Upgrade bị khoá và báo NotifyPanel khi chưa qua level 3 của Galaxy… | TC-MENU-05, TC-MENU-06 | 2/2 đã chạy | Có ca |
| R07 | MapPanel hiển thị 3 chapter; chỉ chapter đã mở khoá mới chọn được; Nex… | TC-MENU-07, TC-MAP-01, TC-MAP-02 | 3/3 đã chạy | Có ca |
| R08 | Level bị khoá (chỉ số > level đã mở) không bấm vào được; level đã mở b… | TC-MAP-03, TC-MAP-04 | 2/2 đã chạy | Có ca |
| R09 | Bấm level n nạp đúng bộ stage DataStage-n (n vượt danh sách thì dùng b… | TC-MAP-06, TC-REG-E | 2/2 đã chạy | Có ca |
| R10 | Boss theo level chapter 1: MiniBoss 1 ở level 1–4, MiniBoss 2 ở level … | TC-MAP-05 | 1/1 đã chạy | Có ca |
| R11 | Thắng level n mở level n+1 (không bao giờ hạ tiến độ); thua không mở; … | TC-MAP-07, TC-MAP-08, TC-MAP-09, TC-MAP-10, TC-PLAY-E2E | 5/5 đã chạy | Có ca |
| R12 | Vòng đời trạng thái game: Menu → InGame → Pause → InGame → Win/GameOve… | TC-STATE-01, TC-STATE-02, TC-STATE-03, TC-STATE-04, TC-STATE-05, TC-STATE-06, TC-STATE-07, TC-STATE-08, TC-STATE-09 | 9/9 đã chạy | Có ca |
| R13 | Chuyển trạng thái bất thường (Pause rồi thoát, thua khi bảng Level Up … | TC-STATE-10, TC-STATE-11, TC-STATE-12 | 3/3 đã chạy | Có ca |
| R14 | Phase trong stage chuyển đúng mốc thời gian dữ liệu; phase boss ở 150–… | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-REG-C | 12/12 đã chạy | Có ca |
| R15 | Boss xuất hiện đúng một lần ở phase cuối, có cutscene và arena, thanh … | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-COMB-10, TC-REG-A | 13/13 đã chạy | Có ca |
| R16 | Boss giết được: HP về 0 tăng KillBoss và kết thúc trận bằng Thắng; HP … | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-COMB-13 | 12/12 đã chạy | Có ca |
| R17 | Boss vào pha nổi giận khi HP hiện tại ≤ 50% HP gốc (khoảng nghỉ chiêu … | TC-COMB-12, TC-REG-D | 2/2 đã chạy | Có ca |
| R18 | Boss dùng kỹ năng; Solar Eater bắn tia laser; vùng nguy hiểm (Fx_Dange… | TC-COMB-09, TC-COMB-11 | 2/2 đã chạy | Có ca |
| R19 | Người chơi di chuyển bằng joystick theo đúng đường input; tốc độ không… | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10 | 10/10 đã chạy | Có ca |
| R20 | Nhặt Stardust cộng khối lượng và bộ đếm quest/stage đúng một lần mỗi m… | TC-COMB-01 | 1/1 đã chạy | Có ca |
| R21 | Ngưỡng khối lượng lên cấp Star: 250 / 750 / 1500 / 3000; lên cấp đổi c… | TC-COMB-02, TC-COMB-03, TC-REG-D | 3/3 đã chạy | Có ca |
| R22 | Lên cấp mở bảng Level Up (timeScale 0), chọn thẻ áp buff, game tiếp tụ… | TC-COMB-04, TC-COMB-05, TC-COMB-06 | 3/3 đã chạy | Có ca |
| R23 | Vệ tinh (planet/meteor) liên kết quỹ đạo quanh Star, bị giới hạn bởi T… | TC-COMB-07, TC-COMB-08 | 2/2 đã chạy | Có ca |
| R24 | Thắng hiện WinPanel và cộng thưởng = khối lượng/10; thua hiện LosePane… | TC-STATE-04, TC-STATE-05, TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PLAY-E2E, TC-COMB-14, TC-COMB-15, TC-COMB-17 | 16/16 đã chạy | Có ca |
| R25 | Các nút trên WinPanel/LosePanel hiển thị và dùng được (Replay, Map, Ne… | TC-STATE-06, TC-STATE-07, TC-STATE-08, TC-STATE-09, TC-COMB-16 | 5/5 đã chạy | Có ca |
| R26 | Tạm dừng dừng thời gian game; Tiếp tục khôi phục trạng thái InGame, ti… | TC-STATE-03, TC-PAUSE-01, TC-PAUSE-03 | 3/3 đã chạy | Có ca |
| R27 | Sau nhiều lần Tạm dừng/Tiếp tục boss vẫn ra đúng giờ theo gameTimer. | TC-PAUSE-02 | 1/1 đã chạy | Có ca |
| R28 | Mua nâng cấp trừ đúng tiền, tăng level; thiếu tiền hoặc đã tối đa thì … | TC-UPG-01, TC-UPG-02, TC-UPG-03, TC-UPG-04 | 4/4 đã chạy | Có ca |
| R29 | Chỉ số nâng cấp có hiệu lực thật trong trận (tốc độ, số vệ tinh…). | TC-UPG-05 | 1/1 đã chạy | Có ca |
| R30 | Nhiệm vụ: tiến độ tăng khi chơi; chỉ nhận thưởng khi hoàn thành và chư… | TC-QUEST-01, TC-QUEST-02, TC-QUEST-03, TC-QUEST-04, TC-QUEST-06 | 5/5 đã chạy | Có ca |
| R31 | Nhiệm vụ ngày đặt lại khi sang ngày mới; trạng thái đã nhận được giữ q… | TC-QUEST-05 | 1/1 đã chạy | Có ca |
| R32 | Thành tựu hiển thị đủ danh sách, tiến độ cập nhật và được lưu. | TC-MENU-04, TC-ACH-01, TC-ACH-02 | 3/3 đã chạy | Có ca |
| R33 | Bật/tắt nhạc và SFX có hiệu lực ngay (mixer, nguồn phát) và được lưu q… | TC-SET-01, TC-SET-02, TC-SET-04 | 3/3 đã chạy | Có ca |
| R34 | Đổi ngôn ngữ (EN/ES) đổi Locale và được lưu qua lần mở lại. | TC-SET-03, TC-SET-04 | 2/2 đã chạy | Có ca |
| R35 | Tiến độ level, tiền, nâng cấp và nhiệm vụ được lưu và tải lại đúng; fi… | TC-SAVE-01, TC-SAVE-02, TC-SAVE-03, TC-SAVE-04, TC-SAVE-05 | 5/5 đã chạy | Có ca |
| R36 | Thoát giữa trận không làm hỏng save và không mở khoá level; tiến độ cũ… | TC-SAVE-06 | 1/1 đã chạy | Có ca |
| R37 | Có nhạc menu, nhạc trong trận, nhạc boss và các SFX (bắn, trúng, nổ, t… | TC-AUDIO-01, TC-AUDIO-02, TC-AUDIO-03, TC-AUDIO-04, TC-AUDIO-05 | 5/5 đã chạy | Có ca |
| R38 | Chữ TMP dùng đúng font (không rơi về font mặc định/thiếu); không có ản… | TC-DISP-01, TC-DISP-02, TC-DISP-03, TC-DISP-04, TC-DISP-05, TC-REG-F | 6/6 đã chạy | Có ca |
| R39 | Bản phát hành không để lộ nút/bảng Cheat cho người chơi. | TC-REL-01 | 1/1 đã chạy | Có ca |
| R40 | Firebase, Facebook, Analytics khi không có mạng không gây lỗi hoặc tre… | TC-REL-02 | 1/1 đã chạy | Có ca |
| R41 | Bản build Windows biên dịch được và chạy 2 phút không crash. | TC-BUILD-01, TC-BUILD-02 | 2/2 đã chạy | Có ca |
| R42 | Hiệu năng: thời gian frame trung bình ≤ 33 ms (≥ 30 fps) và frame tệ n… | TC-PLAY-L01, TC-PLAY-L02, TC-PLAY-L03, TC-PLAY-L04, TC-PLAY-L05, TC-PLAY-L06, TC-PLAY-L07, TC-PLAY-L08, TC-PLAY-L09, TC-PLAY-L10, TC-PERF-01, TC-PERF-02 | 12/12 đã chạy | Có ca |
| R43 | Các thay đổi A–F của phiên sửa (spawn boss an toàn, boss ở 180 s, chỉ … | TC-REG-A, TC-REG-B, TC-REG-C, TC-REG-D, TC-REG-E, TC-REG-F | 6/6 đã chạy | Có ca |

Bao phủ thiết kế: **43/43** yêu cầu có ít nhất một test case.

## Chi tiết kết quả theo yêu cầu

| Yêu cầu | Chi tiết |
|---|---|
| R01 | TC-BOOT-01=Đạt |
| R02 | TC-BOOT-02=Đạt |
| R03 | TC-TUT-02=Bị chặn |
| R04 | TC-TUT-01=Đạt |
| R05 | TC-MENU-01=Không đạt; TC-MENU-02=Đạt; TC-MENU-03=Đạt; TC-MENU-04=Không đạt |
| R06 | TC-MENU-05=Đạt; TC-MENU-06=Đạt |
| R07 | TC-MENU-07=Đạt; TC-MAP-01=Đạt; TC-MAP-02=Đạt |
| R08 | TC-MAP-03=Đạt; TC-MAP-04=Đạt |
| R09 | TC-MAP-06=Đạt; TC-REG-E=Đạt |
| R10 | TC-MAP-05=Đạt |
| R11 | TC-MAP-07=Đạt; TC-MAP-08=Đạt; TC-MAP-09=Đạt; TC-MAP-10=Đạt; TC-PLAY-E2E=Không đạt |
| R12 | TC-STATE-01=Đạt; TC-STATE-02=Đạt; TC-STATE-03=Không đạt; TC-STATE-04=Đạt; TC-STATE-05=Đạt; TC-STATE-06=Đạt; TC-STATE-07=Đạt; TC-STATE-08=Đạt; TC-STATE-09=Đạt |
| R13 | TC-STATE-10=Đạt; TC-STATE-11=Đạt; TC-STATE-12=Đạt |
| R14 | TC-PLAY-L01=Không đạt; TC-PLAY-L02=Không đạt; TC-PLAY-L03=Đạt; TC-PLAY-L04=Không đạt; TC-PLAY-L05=Không đạt; TC-PLAY-L06=Không đạt; TC-PLAY-L07=Không đạt; TC-PLAY-L08=Không đạt; TC-PLAY-L09=Không đạt; TC-PLAY-L10=Không đạt; TC-PLAY-E2E=Không đạt; TC-REG-C=Đạt |
| R15 | TC-PLAY-L01=Không đạt; TC-PLAY-L02=Không đạt; TC-PLAY-L03=Đạt; TC-PLAY-L04=Không đạt; TC-PLAY-L05=Không đạt; TC-PLAY-L06=Không đạt; TC-PLAY-L07=Không đạt; TC-PLAY-L08=Không đạt; TC-PLAY-L09=Không đạt; TC-PLAY-L10=Không đạt; TC-PLAY-E2E=Không đạt; TC-COMB-10=Đạt; TC-REG-A=Đạt |
| R16 | TC-PLAY-L01=Không đạt; TC-PLAY-L02=Không đạt; TC-PLAY-L03=Đạt; TC-PLAY-L04=Không đạt; TC-PLAY-L05=Không đạt; TC-PLAY-L06=Không đạt; TC-PLAY-L07=Không đạt; TC-PLAY-L08=Không đạt; TC-PLAY-L09=Không đạt; TC-PLAY-L10=Không đạt; TC-PLAY-E2E=Không đạt; TC-COMB-13=Đạt |
| R17 | TC-COMB-12=Đạt; TC-REG-D=Đạt |
| R18 | TC-COMB-09=Không test được; TC-COMB-11=Đạt |
| R19 | TC-PLAY-L01=Không đạt; TC-PLAY-L02=Không đạt; TC-PLAY-L03=Đạt; TC-PLAY-L04=Không đạt; TC-PLAY-L05=Không đạt; TC-PLAY-L06=Không đạt; TC-PLAY-L07=Không đạt; TC-PLAY-L08=Không đạt; TC-PLAY-L09=Không đạt; TC-PLAY-L10=Không đạt |
| R20 | TC-COMB-01=Đạt |
| R21 | TC-COMB-02=Đạt; TC-COMB-03=Đạt; TC-REG-D=Đạt |
| R22 | TC-COMB-04=Đạt; TC-COMB-05=Đạt; TC-COMB-06=Đạt |
| R23 | TC-COMB-07=Đạt; TC-COMB-08=Không test được |
| R24 | TC-STATE-04=Đạt; TC-STATE-05=Đạt; TC-PLAY-L01=Không đạt; TC-PLAY-L02=Không đạt; TC-PLAY-L03=Đạt; TC-PLAY-L04=Không đạt; TC-PLAY-L05=Không đạt; TC-PLAY-L06=Không đạt; TC-PLAY-L07=Không đạt; TC-PLAY-L08=Không đạt; TC-PLAY-L09=Không đạt; TC-PLAY-L10=Không đạt; TC-PLAY-E2E=Không đạt; TC-COMB-14=Đạt; TC-COMB-15=Không đạt; TC-COMB-17=Đạt |
| R25 | TC-STATE-06=Đạt; TC-STATE-07=Đạt; TC-STATE-08=Đạt; TC-STATE-09=Đạt; TC-COMB-16=Đạt |
| R26 | TC-STATE-03=Không đạt; TC-PAUSE-01=Không đạt; TC-PAUSE-03=Không đạt |
| R27 | TC-PAUSE-02=Đạt |
| R28 | TC-UPG-01=Đạt; TC-UPG-02=Đạt; TC-UPG-03=Đạt; TC-UPG-04=Đạt |
| R29 | TC-UPG-05=Đạt |
| R30 | TC-QUEST-01=Đạt; TC-QUEST-02=Đạt; TC-QUEST-03=Đạt; TC-QUEST-04=Đạt; TC-QUEST-06=Đạt |
| R31 | TC-QUEST-05=Không đạt |
| R32 | TC-MENU-04=Không đạt; TC-ACH-01=Không đạt; TC-ACH-02=Không test được |
| R33 | TC-SET-01=Đạt; TC-SET-02=Đạt; TC-SET-04=Không đạt |
| R34 | TC-SET-03=Đạt; TC-SET-04=Không đạt |
| R35 | TC-SAVE-01=Đạt; TC-SAVE-02=Đạt; TC-SAVE-03=Đạt; TC-SAVE-04=Đạt; TC-SAVE-05=Đạt |
| R36 | TC-SAVE-06=Đạt |
| R37 | TC-AUDIO-01=Không đạt; TC-AUDIO-02=Không đạt; TC-AUDIO-03=Không đạt; TC-AUDIO-04=Đạt; TC-AUDIO-05=Không đạt |
| R38 | TC-DISP-01=Không đạt; TC-DISP-02=Đạt; TC-DISP-03=Không đạt; TC-DISP-04=Đạt; TC-DISP-05=Không test được; TC-REG-F=Không đạt |
| R39 | TC-REL-01=Đạt |
| R40 | TC-REL-02=Đạt |
| R41 | TC-BUILD-01=Không đạt; TC-BUILD-02=Bị chặn |
| R42 | TC-PLAY-L01=Không đạt; TC-PLAY-L02=Không đạt; TC-PLAY-L03=Đạt; TC-PLAY-L04=Không đạt; TC-PLAY-L05=Không đạt; TC-PLAY-L06=Không đạt; TC-PLAY-L07=Không đạt; TC-PLAY-L08=Không đạt; TC-PLAY-L09=Không đạt; TC-PLAY-L10=Không đạt; TC-PERF-01=Đạt; TC-PERF-02=Đạt |
| R43 | TC-REG-A=Đạt; TC-REG-B=Đạt; TC-REG-C=Đạt; TC-REG-D=Đạt; TC-REG-E=Đạt; TC-REG-F=Không đạt |
