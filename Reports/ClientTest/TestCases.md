# Đặc tả test case

Cấu trúc theo IEEE 829 / ISO/IEC/IEEE 29119-3. Kỹ thuật thiết kế theo ISTQB: phân vùng tương đương, giá trị biên, chuyển trạng thái, bảng quyết định, use case, hồi quy, smoke, phi chức năng. Cột **Kết quả thực tế / Trạng thái / Bằng chứng** được điền từ `results/results.json` sau khi chạy (xem `Reports/ClientTest_Report.md`). Bản mở bằng Excel: `TestCases.csv`.

Trạng thái hợp lệ: Đạt / Không đạt / Bị chặn / Không test được / Chưa chạy.

## Tổng hợp theo nhóm

| Nhóm | Số ca | Đạt | Không đạt | Bị chặn | Không test được | Chưa chạy |
|---|---:|---:|---:|---:|---:|---:|
| Khởi động (BOOT) | 2 | 0 | 0 | 0 | 0 | 2 |
| Tutorial (TUT) | 2 | 0 | 0 | 0 | 0 | 2 |
| Menu chính (MENU) | 7 | 0 | 0 | 0 | 0 | 7 |
| Chọn chapter / level (MAP) | 10 | 0 | 0 | 0 | 0 | 10 |
| Chuyển trạng thái (STATE) | 12 | 0 | 0 | 0 | 0 | 12 |
| Chơi chapter 1 (bot) (PLAY) | 11 | 0 | 0 | 0 | 0 | 11 |
| Trong trận (COMB) | 17 | 0 | 0 | 0 | 0 | 17 |
| Tạm dừng / Tiếp tục (PAUSE) | 3 | 0 | 0 | 0 | 0 | 3 |
| Nâng cấp vĩnh viễn (UPG) | 5 | 0 | 0 | 0 | 0 | 5 |
| Nhiệm vụ (QUEST) | 6 | 0 | 0 | 0 | 0 | 6 |
| Thành tựu (ACH) | 2 | 0 | 0 | 0 | 0 | 2 |
| Cài đặt (SET) | 4 | 0 | 0 | 0 | 0 | 4 |
| Lưu / Tải (SAVE) | 6 | 0 | 0 | 0 | 0 | 6 |
| Âm thanh (AUDIO) | 5 | 0 | 0 | 0 | 0 | 5 |
| Hiển thị (DISP) | 5 | 0 | 0 | 0 | 0 | 5 |
| Bản phát hành (REL) | 2 | 0 | 0 | 0 | 0 | 2 |
| Build Windows (BUILD) | 2 | 0 | 0 | 0 | 0 | 2 |
| Hiệu năng (PERF) | 2 | 0 | 0 | 0 | 0 | 2 |
| Hồi quy A–F (REG) | 6 | 0 | 0 | 0 | 0 | 6 |
| **Tổng** | **109** | **0** | **0** | **0** | **0** | **109** |

## Khởi động (BOOT)

### TC-BOOT-01 — Khởi động Main với save mới

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R01 |
| Kỹ thuật thiết kế | Smoke |
| Mức ưu tiên | Cao |
| Điều kiện trước | Không có file save, PlayerPrefs sạch |
| Dữ liệu test | — |
| Các bước | 1) Xoá save. 2) Nạp scene Main. 3) Chờ 2 giây. 4) Đọc GameManager.gameCurrentState, OpenPanel, log. |
| Kết quả mong đợi | Không có exception; state = Menu; OpenPanel đang hiển thị; có nhạc menu. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-BOOT-02 — Giá trị mặc định của save mới

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R02 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Không có file save |
| Dữ liệu test | — |
| Các bước | 1) Xoá save. 2) Nạp Main. 3) Đọc SaveManager.save và file data.ss trên đĩa. |
| Kết quả mong đợi | File data.ss được tạo; mapIndex=0; mapLevelIndices toàn 0; 9 nâng cấp = Lv1; ownedDarkMatter=0. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Tutorial (TUT)

### TC-TUT-01 — Hành vi thực tế của cờ isIgnoreTutorial trong scene

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R04 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Save mới, scene Main đang để isIgnoreTutorial |
| Dữ liệu test | isIgnoreTutorial theo scene |
| Các bước | 1) Save mới. 2) Bấm Play ở OpenPanel. 3) Đọc StageSystem.currentGameStageType, MapPanel/StartGame. |
| Kết quả mong đợi | Ghi lại tutorial có chạy hay không; hành vi khớp với giá trị cờ (bỏ qua → vào MapPanel/Normal). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-TUT-02 — Chạy tutorial từ save mới đến hết

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R03 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Save mới; cờ isIgnoreTutorial bật tạm thời tắt trên instance runtime (không sửa scene) |
| Dữ liệu test | isIgnoreTutorial=false |
| Các bước | 1) Save mới. 2) Tắt cờ trên instance. 3) Bấm Play. 4) Bot làm theo tutorial (di chuyển, ăn stardust…) tới tối đa 8 phút game. 5) Đọc TutorialStageSystem.IsCompleted. |
| Kết quả mong đợi | Tutorial đi hết, IsCompleted = true, game chuyển sang lượt thường; không exception. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Menu chính (MENU)

### TC-MENU-01 — OpenPanel hiển thị đủ 4 nút

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R05 |
| Kỹ thuật thiết kế | Smoke |
| Mức ưu tiên | Cao |
| Điều kiện trước | Save mới |
| Dữ liệu test | — |
| Các bước | 1) Nạp Main. 2) Liệt kê Button trong OpenPanel, kiểm tra interactable. |
| Kết quả mong đợi | Play, Quest, Achievement, Upgrade đều hiện và tương tác được. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MENU-02 — Play mở MapPanel

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R05 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Save mới, isIgnoreTutorial |
| Dữ liệu test | — |
| Các bước | 1) Bấm Play (qua EventSystem). 2) Đọc HUDSystem.GetActivePanel<MapPanel>. |
| Kết quả mong đợi | MapPanel hiển thị, OpenPanel ẩn. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MENU-03 — Quest rồi quay lại menu

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R05 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Menu |
| Dữ liệu test | — |
| Các bước | 1) Bấm Quest. 2) Đóng QuestPanel. 3) Kiểm tra OpenPanel. |
| Kết quả mong đợi | QuestPanel mở được; khi đóng, OpenPanel hiện lại. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MENU-04 — Achievement mở được

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R05, R32 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Menu |
| Dữ liệu test | — |
| Các bước | 1) Bấm Achievement. 2) Đọc AchivementPanel và số mục thành tựu. |
| Kết quả mong đợi | AchivementPanel mở; hiển thị đủ mục. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MENU-05 — Upgrade bị khoá khi level < 3

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R06 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0] = 2 |
| Dữ liệu test | levelIndex=2 (biên dưới) |
| Các bước | 1) Bấm Upgrade. |
| Kết quả mong đợi | NotifyPanel hiện thông báo; UpgradePanel không mở. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MENU-06 — Upgrade mở khi level = 3

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R06 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0] = 3 |
| Dữ liệu test | levelIndex=3 (biên) |
| Các bước | 1) Bấm Upgrade. |
| Kết quả mong đợi | UpgradePanel mở; OpenPanel ẩn. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MENU-07 — Back từ MapPanel về OpenPanel

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R07 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | MapPanel đang mở |
| Dữ liệu test | — |
| Các bước | 1) Bấm Back trên MapPanel. |
| Kết quả mong đợi | OpenPanel hiện; MapPanel ẩn. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Chọn chapter / level (MAP)

### TC-MAP-01 — Save mới: chỉ chapter 1 chọn được

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R07 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Save mới |
| Dữ liệu test | mapIndex=0 |
| Các bước | 1) Mở MapPanel. 2) Đọc interactable của 3 nút chapter. |
| Kết quả mong đợi | Chapter 1 chọn được; chapter 2, 3 bị khoá. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-02 — Chuyển 3 chapter bằng Next/Prev

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R07 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapIndex=2 (đã mở cả 3) |
| Dữ liệu test | 3 chapter |
| Các bước | 1) Mở MapPanel. 2) Bấm Next 3 lần, Prev 3 lần. 3) Mỗi lần đọc tên chapter, tên boss, GameData.selectedMapIndex. |
| Kết quả mong đợi | Đi vòng 0→1→2→0 và ngược lại; tên chapter/boss đúng từng chapter (galaxy-1/2/3). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-03 — Save mới: level 1 mở, level 2–10 khoá

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R08 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Save mới |
| Dữ liệu test | mapLevelIndices[0]=0 |
| Các bước | 1) Mở MapPanel. 2) Bấm level 2 qua EventSystem. 3) Bấm level 1 (không khởi động trận trong ca này). |
| Kết quả mong đợi | Level 1 interactable; level 2–10 không interactable và bấm không khởi động trận. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-04 — Số level mở theo tiến độ 0 / 4 / 9

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R08 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0] ∈ {0,4,9} |
| Dữ liệu test | 0, 4, 9 (biên trên là 9) |
| Các bước | 1) Với mỗi giá trị nạp save và mở MapPanel. 2) Đếm level interactable. |
| Kết quả mong đợi | Số level mở = giá trị + 1 (1, 5, 10). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-05 — Boss theo level 1/4/5/9/10 ở chapter 1

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R10 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0]=9 |
| Dữ liệu test | level 1,4,5,9,10 (biên 4/5, 9/10) |
| Các bước | 1) Bấm từng level qua UI. 2) Đọc SpawnPlanets.CharacterInfos[Boss].name rồi thoát. |
| Kết quả mong đợi | Level 1,4 → MiniBoss 1; level 5,9 → MiniBoss 2; level 10 → Solar Eater. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-06 — Mỗi level nạp đúng DataStage-n

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R09 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0]=9 |
| Dữ liệu test | level 1..10; chỉ số 9 (cuối), chỉ số 10/11 (vượt) |
| Các bước | 1) Bấm từng level 1..10 và đọc StageSystem.stageData.name. 2) Gọi InitGame với chỉ số -1/10/11. |
| Kết quả mong đợi | Level n → DataStage-n; chỉ số vượt danh sách không ném lỗi (dùng bộ cuối hoặc giữ nguyên). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-07 — Bảng quyết định mở khoá level: thắng level giữa

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R11 |
| Kỹ thuật thiết kế | Bảng quyết định |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0]=0, đang ở level 1 |
| Dữ liệu test | Thắng, level không cuối |
| Các bước | 1) Vào level 1. 2) Chuyển trạng thái Win. 3) Đọc mapLevelIndices. |
| Kết quả mong đợi | mapLevelIndices[0] = 1 (level 2 mở). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-08 — Bảng quyết định: thắng level cuối (10)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R11 |
| Kỹ thuật thiết kế | Bảng quyết định |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0]=9, mapIndex=0, vào level 10 |
| Dữ liệu test | Thắng, level cuối |
| Các bước | 1) Vào level 10. 2) Win. 3) Đọc mapIndex, mapLevelIndices. |
| Kết quả mong đợi | mapIndex tăng 1 (chapter 2 mở); không lỗi. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-09 — Bảng quyết định: thua

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R11 |
| Kỹ thuật thiết kế | Bảng quyết định |
| Mức ưu tiên | Cao |
| Điều kiện trước | mapLevelIndices[0]=0, đang ở level 1 |
| Dữ liệu test | Thua, level không cuối |
| Các bước | 1) Vào level 1. 2) GameOver. 3) Đọc mapLevelIndices. |
| Kết quả mong đợi | mapLevelIndices không đổi. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-MAP-10 — Bảng quyết định: thắng lại level cũ không hạ tiến độ

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R11 |
| Kỹ thuật thiết kế | Bảng quyết định |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | mapLevelIndices[0]=5, chơi lại level 2 |
| Dữ liệu test | Thắng, level < tiến độ |
| Các bước | 1) Vào level 2 (chỉ số 1). 2) Win. 3) Đọc mapLevelIndices. |
| Kết quả mong đợi | mapLevelIndices[0] vẫn 5. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Chuyển trạng thái (STATE)

### TC-STATE-01 — Menu → InGame bằng nút Play/level

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Menu |
| Dữ liệu test | level 1 |
| Các bước | 1) Play → level 1. 2) Đọc state, player.active, StageSystem.isGameRunning. |
| Kết quả mong đợi | state = InGame; Player active; isGameRunning = true; InGamePanel hiện. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-02 — InGame → Pause (nút cài đặt)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | — |
| Các bước | 1) Bấm nút Setting trong InGamePanel. 2) Đọc state, timeScale, gameTimer sau 1 s thực. |
| Kết quả mong đợi | state = Pause; timeScale = 0; gameTimer đứng yên. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-03 — Pause → InGame (nút Continue)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12, R26 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang Pause |
| Dữ liệu test | — |
| Các bước | 1) Bấm Continue. 2) Chờ 1 s thực. 3) Đọc state, timeScale, gameTimer. |
| Kết quả mong đợi | state = InGame; timeScale > 0; gameTimer tăng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-04 — InGame → Win

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12, R24 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | Win |
| Các bước | 1) Đưa game tới Win (ChangeGameState(Win) – ca mức trạng thái). 2) Đọc WinPanel. |
| Kết quả mong đợi | WinPanel hiển thị; InGamePanel ẩn; Player ẩn. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-05 — InGame → GameOver

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12, R24 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | GameOver |
| Các bước | 1) Người chơi chết (TakeDamage đúng bằng HP). 2) Đọc LosePanel, state. |
| Kết quả mong đợi | state = GameOver; LosePanel hiển thị; InGamePanel ẩn. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-06 — Win → Menu (nút Map)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12, R25 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | WinPanel hiển thị |
| Dữ liệu test | — |
| Các bước | 1) Bấm nút Map trên WinPanel. 2) Chờ scene nạp lại. 3) Đọc state. |
| Kết quả mong đợi | Về scene Main ở Menu; timeScale hợp lệ. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-07 — Lose → Menu (nút Map)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12, R25 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | LosePanel hiển thị |
| Dữ liệu test | — |
| Các bước | 1) Bấm nút Map trên LosePanel. 2) Đọc state. |
| Kết quả mong đợi | Về Menu; không exception. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-08 — Lose → InGame (Replay)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12, R25 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | LosePanel hiển thị |
| Dữ liệu test | — |
| Các bước | 1) Bấm Replay. 2) Chờ nạp scene. 3) Đọc state, stageData. |
| Kết quả mong đợi | Vào lại đúng level; state = InGame. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-09 — Win → level kế (nút Next)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R12, R25 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Thắng level 1 |
| Dữ liệu test | — |
| Các bước | 1) Bấm Next trên WinPanel. 2) Đọc selectedLvIndex, stageData. |
| Kết quả mong đợi | Vào level 2 với DataStage-2; state = InGame. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-10 — Pause rồi Save&Exit (chuyển sai: thoát khi đang Pause)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R13 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang Pause |
| Dữ liệu test | — |
| Các bước | 1) Pause. 2) Bấm Save&Exit. 3) Đọc timeScale, state sau khi scene nạp. |
| Kết quả mong đợi | Về Menu; timeScale > 0; game không đứng im. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-11 — Thua khi bảng Level Up đang mở

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R13 |
| Kỹ thuật thiết kế | Chuyển trạng thái + Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi, bảng Level Up mở (timeScale 0) |
| Dữ liệu test | — |
| Các bước | 1) Gây lên cấp để mở bảng. 2) Khi bảng mở, người chơi chết. 3) Đọc LosePanel, timeScale. |
| Kết quả mong đợi | Hiện LosePanel; không kẹt timeScale 0 sau khi chọn nút; không exception. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-STATE-12 — Mở Setting khi bảng Level Up đang mở

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R13 |
| Kỹ thuật thiết kế | Chuyển trạng thái + Đoán lỗi (error guessing) |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Bảng Level Up mở |
| Dữ liệu test | — |
| Các bước | 1) Mở bảng Level Up. 2) Bấm nút Setting. 3) Continue. 4) Chọn thẻ. |
| Kết quả mong đợi | Sau khi chọn thẻ game chạy bình thường (timeScale > 0). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Chơi chapter 1 (bot) (PLAY)

### TC-PLAY-L01 — Bot chơi chapter 1 level 1 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 1 đã mở; bot không gian lận; timeScale thật (1.2 do HUDSystem đặt) |
| Dữ liệu test | Boss: MiniBoss 1; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L02 — Bot chơi chapter 1 level 2 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 2 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 1; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L03 — Bot chơi chapter 1 level 3 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 3 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 1; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L04 — Bot chơi chapter 1 level 4 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 4 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 1; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L05 — Bot chơi chapter 1 level 5 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 5 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 2; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L06 — Bot chơi chapter 1 level 6 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 6 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 2; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L07 — Bot chơi chapter 1 level 7 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 7 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 2; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L08 — Bot chơi chapter 1 level 8 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 8 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 2; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L09 — Bot chơi chapter 1 level 9 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 9 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: MiniBoss 2; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-L10 — Bot chơi chapter 1 level 10 (2 lần)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R14, R15, R16, R19, R24, R42 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 10 đã mở; bot không gian lận; timeScale 3 |
| Dữ liệu test | Boss: Solar Eater; giới hạn 12 phút game/lần |
| Các bước | 1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time. |
| Kết quả mong đợi | Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PLAY-E2E — Chơi chapter 1 từ đầu đến cuối bằng tiến độ thật

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R11, R14, R15, R16, R24 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Save mới, bot không gian lận |
| Dữ liệu test | Level 1→10 |
| Các bước | 1) Thắng tuần tự level 1..10 bằng UI. 2) Kẹt thì ghi 'kẹt ở level n' và mở khoá bằng save (ghi rõ). |
| Kết quả mong đợi | Level n+1 tự mở sau khi thắng level n; hoàn thành chapter 1 không cần mở khoá thủ công. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Trong trận (COMB)

### TC-COMB-01 — Nhặt Stardust: khối lượng và bộ đếm khớp nhau, mỗi mảnh một lần

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R20 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi, chưa có nguồn khối lượng khác |
| Dữ liệu test | 20 giây đầu |
| Các bước | 1) Bot di chuyển tới stardust gần nhất 20 s. 2) So Δ(CollectStardust), Δ(quest AbsorbStardust), Δ(mass). |
| Kết quả mong đợi | Ba đại lượng bằng nhau (MassGainAmplification = 0): mỗi mảnh đếm đúng một lần. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-02 — Ngưỡng lên cấp Star – 249/250/251

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R21 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi, Star cấp 1 |
| Dữ liệu test | mass 249, 250, 251 |
| Các bước | 1) Đặt khối lượng (ca hộp trắng) 249 → gọi OnGainExp → đọc LevelStatIndex. 2) Lặp 250, 251. |
| Kết quả mong đợi | 249 → cấp 0; 250 → cấp 1; 251 → cấp 1. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-03 — Ngưỡng lên cấp Star – 2999/3000

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R21 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi, Star cấp 4 (mass 1500) |
| Dữ liệu test | mass 2999, 3000 |
| Các bước | 1) Đặt khối lượng 2999 rồi 3000, gọi OnGainExp, đọc LevelStatIndex. |
| Kết quả mong đợi | 2999 → cấp 3; 3000 → cấp 4 (cấp tối đa). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-04 — Bảng Level Up: mở, chọn thẻ, tiếp tục

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R22 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | 1 lần lên cấp |
| Các bước | 1) Gây lên cấp bằng mass 250. 2) Chờ bảng PanelLevelUp. 3) Đọc timeScale, số thẻ. 4) Bấm thẻ đầu qua UI. 5) Đọc timeScale, SkillUIItem trong InGamePanel. |
| Kết quả mong đợi | Bảng mở với ≥ 1 thẻ và timeScale 0; sau khi chọn: bảng ẩn, timeScale > 0, có biểu tượng kỹ năng trong HUD. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-05 — Bảng Level Up không có ô trắng Image1

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R22 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Bảng Level Up đang mở |
| Dữ liệu test | — |
| Các bước | 1) Quét Image trong PanelLevelUp: active, enabled, sprite null, alpha > 0. |
| Kết quả mong đợi | Không có Image trắng không sprite đang hiển thị. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-06 — KT05: thẻ HP tăng MaxHp và HP hiện tại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R22 |
| Kỹ thuật thiết kế | Hộp trắng (kiểm tra mức thành phần) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | BuffMaxHP cấp 1 |
| Các bước | 1) Ghi HP hiện tại/tối đa. 2) Áp BuffMaxHP bằng đúng hàm InitBuff mà thẻ gọi. 3) Ghi lại. |
| Kết quả mong đợi | MaxHp tăng; HP hiện tại tăng cùng tỉ lệ; HP không vượt tối đa. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-07 — Vệ tinh liên kết quỹ đạo (bot thu planet)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R23 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Trận có Planet/vệ tinh |
| Dữ liệu test | — |
| Các bước | 1) Bot theo Planet tag. 2) Ghi max listSatellites.Count và TotalUnit. |
| Kết quả mong đợi | Số vệ tinh ≤ TotalUnit; vệ tinh quay quanh người chơi. (Ghi 'không kích hoạt' nếu không gặp.) |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-08 — Tàu alien sinh ra và hạ được

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R23 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Đang chơi, stage có Spaceship |
| Dữ liệu test | — |
| Các bước | 1) Chơi 60 s. 2) Ghi quest DestroySpaceship và số alien đã sinh. |
| Kết quả mong đợi | Alien xuất hiện; bộ đếm DestroySpaceship tăng khi hạ. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-09 — Cảnh báo vùng nguy hiểm Fx_DangerZone

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R18 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Chiến đấu boss |
| Dữ liệu test | — |
| Các bước | 1) Quét GameObject Fx_DangerZone active trong lúc đánh boss. |
| Kết quả mong đợi | Ghi nhận khi nào hiện; không MissingReference. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-10 — Boss: cutscene và arena

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R15 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Boss vừa xuất hiện |
| Dữ liệu test | — |
| Các bước | 1) Khi boss ra, theo dõi camera orthographic size, bossWarning, joystick, arena sau 6 s. |
| Kết quả mong đợi | Camera zoom ra 15 rồi trả lại; bossWarning bật rồi tắt; joystick bị ẩn rồi hiện lại; arena được tạo. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-11 — Boss dùng kỹ năng, Solar Eater bắn laser

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R18 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Đang đánh boss |
| Dữ liệu test | — |
| Các bước | 1) Theo dõi _state của BaseBoss, SolarLaserBullet active trong 60 s đánh boss. |
| Kết quả mong đợi | Boss chuyển DoAbility ít nhất 1 lần; Solar Eater có laser. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-12 — Pha nổi giận: HP 51% / 50% / 49%

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R17 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | Boss đang sống |
| Dữ liệu test | HP hiện tại = 51%, 50%, 49% HP gốc |
| Các bước | 1) Đặt HP boss (ca hộp trắng). 2) Gọi RandomDelayToNext 30 lần, đo khoảng nghỉ. |
| Kết quả mong đợi | 51% → khoảng nghỉ ∈ [5,10]; 50% và 49% → ∈ [2,5] (giảm nửa). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-13 — Boss HP về 0: biên 1 và 0

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R16 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | Boss đang sống |
| Dữ liệu test | damage = maxHp-1, maxHp |
| Các bước | 1) Gây sát thương maxHp-1. 2) Đọc isDead, KillBoss. 3) Gây thêm 1. |
| Kết quả mong đợi | maxHp-1 → boss sống, chưa thắng; về 0 → boss chết, KillBoss=1, game vào Win. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-14 — Thắng: WinPanel và phần thưởng = mass/10

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R24 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | mass 9, 10, 11 |
| Các bước | 1) Đặt mass → Win. 2) So tiền trước/sau và số hiển thị. |
| Kết quả mong đợi | Thưởng = ⌊mass/10⌋ cộng đúng một lần; số hiển thị khớp. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-15 — Thua: LosePanel và phần thưởng = mass/20 đúng một lần

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R24 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | mass 19, 20, 100 |
| Các bước | 1) Đặt mass → người chơi chết. 2) So tiền trước/sau và số hiển thị. |
| Kết quả mong đợi | Thưởng = ⌊mass/20⌋ cộng một lần; số hiển thị khớp tiền thực nhận. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-16 — LosePanel: nút Replay/Map hiện và dùng được

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R25 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | LosePanel hiển thị |
| Dữ liệu test | — |
| Các bước | 1) Chờ 2 s. 2) Đọc localScale và nút; bấm Replay/Map qua EventSystem. |
| Kết quả mong đợi | Nút có localScale ≠ 0, nhìn thấy; bấm được. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-COMB-17 — Hồi sinh sau khi chết

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R24 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Thấp |
| Điều kiện trước | Đang chơi (Normal) |
| Dữ liệu test | — |
| Các bước | 1) Người chơi chết. 2) Ghi lại: có hồi sinh (BasicReSpawn/ReSpawnPlayer) hay GameOver ngay. |
| Kết quả mong đợi | Ghi nhận luồng thực tế (thiết kế hiện tại: GameOver ngay, không hồi sinh). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Tạm dừng / Tiếp tục (PAUSE)

### TC-PAUSE-01 — Pause/Continue 5 lần: gameTimer và timeScale

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R26 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi (bot sống) |
| Dữ liệu test | 5 vòng |
| Các bước | 1) Mỗi vòng: Pause (1 s thực) rồi Continue (1 s thực). 2) Đọc gameTimer, timeScale, state. |
| Kết quả mong đợi | Pause: gameTimer đứng; Continue: gameTimer tăng; timeScale ≥ 1; state InGame. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PAUSE-02 — Boss vẫn ra đúng giờ sau Pause/Continue

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R27 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Level 1, bot sống |
| Dữ liệu test | Pause ở ~60 s và ~120 s |
| Các bước | 1) Chơi, Pause/Continue 2 lần. 2) Đo gameTimer lúc boss xuất hiện. |
| Kết quả mong đợi | Boss ra ở gameTimer ≈ 180 s (±3 s) dù đã Pause. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PAUSE-03 — Sau Continue GameManager.gameCurrentState phải là InGame

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R26 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang Pause |
| Dữ liệu test | — |
| Các bước | 1) Pause → Continue. 2) Đọc gameCurrentState; kiểm tra các nơi phụ thuộc state. |
| Kết quả mong đợi | gameCurrentState = InGame (lỗi 'kẹt Pause' của Codex không còn). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Nâng cấp vĩnh viễn (UPG)

### TC-UPG-01 — UpgradePanel có 9 thẻ

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R28 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | mapLevelIndices[0]=3 |
| Dữ liệu test | — |
| Các bước | 1) Mở UpgradePanel. 2) Đếm UpgradeCard và so với 9 asset UpgradeInfo. |
| Kết quả mong đợi | Đủ 9 thẻ, mỗi thẻ có tiêu đề/giá. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-UPG-02 — Mua nâng cấp: biên tiền price-1 / price / price+1

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R28 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | Thẻ Speed Lv1 |
| Dữ liệu test | tiền = price-1, price, price+1 |
| Các bước | 1) Đặt tiền. 2) Bấm Upgrade trên thẻ Speed. 3) Đọc tiền, speedUpgradeLv. |
| Kết quả mong đợi | price-1: không mua; price: mua, tiền = 0, Lv2; price+1: mua, tiền còn 1. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-UPG-03 — Cả 9 loại thẻ mua được và tăng level

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R28 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Tiền dư |
| Dữ liệu test | 9 loại |
| Các bước | 1) Với mỗi thẻ bấm Upgrade một lần. 2) So level và tiền. |
| Kết quả mong đợi | Mỗi loại tăng đúng 1 level và trừ đúng giá. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-UPG-04 — Thẻ ở cấp tối đa không mua được

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R28 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Speed ở cấp tối đa |
| Dữ liệu test | level = max |
| Các bước | 1) Nâng Speed tới tối đa. 2) Bấm Upgrade thêm. |
| Kết quả mong đợi | Không đổi level, không trừ tiền; nút ẩn/không tương tác. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-UPG-05 — Hiệu lực nâng cấp trong trận: Speed và MoreUnit

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R29 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Mua Speed Lv2 và MoreUnit Lv2 |
| Dữ liệu test | — |
| Các bước | 1) So player.maxSpeed và TotalUnit lúc vào trận giữa save Lv1 và Lv2. |
| Kết quả mong đợi | maxSpeed tăng theo bảng; TotalUnit tăng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Nhiệm vụ (QUEST)

### TC-QUEST-01 — QuestPanel liệt kê 6 nhiệm vụ + QuestAll

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R30 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Menu |
| Dữ liệu test | — |
| Các bước | 1) Mở QuestPanel. 2) Đếm mục. |
| Kết quả mong đợi | 6 nhiệm vụ và 1 nhiệm vụ lớn. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-QUEST-02 — Tiến độ AbsorbStardust tăng khi chơi

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R30 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | — |
| Các bước | 1) Chơi 20 s. 2) Đọc quest AbsorbStardust trước/sau. |
| Kết quả mong đợi | Bộ đếm tăng bằng số mảnh nhặt. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-QUEST-03 — Bảng quyết định nhận thưởng (xong/chưa × đã nhận/chưa)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R30 |
| Kỹ thuật thiết kế | Bảng quyết định |
| Mức ưu tiên | Cao |
| Điều kiện trước | Quest AbsorbStardust |
| Dữ liệu test | 4 tổ hợp |
| Các bước | 1) Đặt tiến độ và cờ đã nhận theo từng tổ hợp. 2) Mở QuestPanel. 3) Bấm Claim (qua EventSystem). 4) So tiền. |
| Kết quả mong đợi | Chỉ (xong, chưa nhận) nhận được 1000; 3 tổ hợp còn lại không đổi tiền. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-QUEST-04 — Không nhận được hai lần (KT08)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R30 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Quest đã xong |
| Dữ liệu test | — |
| Các bước | 1) Claim. 2) Claim lại. 3) Thoát, nạp lại, Claim lần nữa. |
| Kết quả mong đợi | Tiền chỉ tăng một lần; trạng thái Claimed giữ sau khi nạp lại. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-QUEST-05 — Sang ngày mới: nhiệm vụ ngày đặt lại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R31 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | loginDay = hôm qua |
| Dữ liệu test | Hôm qua / hôm nay |
| Các bước | 1) Đặt tiến độ, loginDay = hôm qua. 2) Nạp lại. 3) Đọc tiến độ, cờ đã nhận. |
| Kết quả mong đợi | Nhiệm vụ ngày về 0 và có thể nhận lại; ghi nhận hành vi thực tế. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-QUEST-06 — QuestAll chỉ nhận sau 6 nhiệm vụ

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R30 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | — |
| Dữ liệu test | 5 và 6 nhiệm vụ đã nhận |
| Các bước | 1) Nhận 5 nhiệm vụ → QuestAll. 2) Nhận thêm 1 → QuestAll. |
| Kết quả mong đợi | 5: không nhận được QuestAll; 6: nhận 6000. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Thành tựu (ACH)

### TC-ACH-01 — AchivementPanel liệt kê đủ thành tựu

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R32 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Menu |
| Dữ liệu test | — |
| Các bước | 1) Mở AchivementPanel. 2) Đếm mục hiển thị. |
| Kết quả mong đợi | Hiển thị đủ 8 thành tựu, không MissingReference. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-ACH-02 — Cập nhật tiến độ thành tựu

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R32 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Thấp |
| Điều kiện trước | Menu |
| Dữ liệu test | Supremacy +1 |
| Các bước | 1) AchivementManager.UpdateProgress. 2) Đọc progress. |
| Kết quả mong đợi | Tiến độ tăng; isDone chuyển true khi đủ. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Cài đặt (SET)

### TC-SET-01 — Bật/tắt nhạc và nhớ sau khi nạp lại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R33 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | SettingPanel mở |
| Dữ liệu test | Music on→off→on |
| Các bước | 1) Bấm nút Music. 2) Đọc MusicEnabled, mixer 'Music'. 3) Nạp lại scene, đọc lại. |
| Kết quả mong đợi | Tắt: mixer -80 dB và PlayerPrefs musicOn=0; giữ nguyên sau nạp lại. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SET-02 — Bật/tắt SFX và nhớ sau khi nạp lại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R33 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | SettingPanel mở |
| Dữ liệu test | Sfx on→off→on |
| Các bước | 1) Bấm nút SFX. 2) Gọi PlaySFX khi tắt. 3) Nạp lại. |
| Kết quả mong đợi | Tắt: PlaySFX không phát; mixer -80 dB; giữ sau nạp lại. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SET-03 — Đổi ngôn ngữ EN ↔ ES và nhớ sau khi nạp lại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R34 |
| Kỹ thuật thiết kế | Phân vùng tương đương + Giá trị biên |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | SettingPanel mở |
| Dữ liệu test | LanguageCount 1,2 |
| Các bước | 1) Bấm nút Spanish. 2) Đọc SelectedLocale, save.LanguageCount. 3) Nạp lại. |
| Kết quả mong đợi | Locale đổi và LanguageCount lưu 2; giữ sau nạp lại; quay lại English được. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SET-04 — Chỉ số ngôn ngữ ngoài danh sách Locale

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R33, R34 |
| Kỹ thuật thiết kế | Giá trị biên |
| Mức ưu tiên | Thấp |
| Điều kiện trước | save.LanguageCount = 3 |
| Dữ liệu test | LanguageCount = 0 và 3 (biên danh sách) |
| Các bước | 1) Đặt LanguageCount rồi nạp Main/SettingPanel. |
| Kết quả mong đợi | Không exception, dùng Locale hợp lệ. (Ghi nhận nếu IndexOutOfRange.) |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Lưu / Tải (SAVE)

### TC-SAVE-01 — Tiến độ level và chapter được lưu qua lần mở lại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R35 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Thắng level 1 |
| Dữ liệu test | — |
| Các bước | 1) Thắng level 1 (mở level 2). 2) Nạp lại scene (tải từ đĩa). 3) Đọc mapLevelIndices, mở MapPanel. |
| Kết quả mong đợi | Level 2 vẫn mở sau khi nạp lại. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SAVE-02 — Tiền và nâng cấp được lưu

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R35 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Cao |
| Điều kiện trước | Tiền = 777, Speed Lv3 |
| Dữ liệu test | — |
| Các bước | 1) Đặt tiền và nâng cấp qua UI. 2) Nạp lại. 3) Đọc. |
| Kết quả mong đợi | Giá trị còn nguyên. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SAVE-03 — Nhiệm vụ được lưu

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R35 |
| Kỹ thuật thiết kế | Use case / E2E |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Tiến độ quest = 7; 1 quest đã nhận |
| Dữ liệu test | — |
| Các bước | 1) Nạp lại. 2) Đọc questSavedData. |
| Kết quả mong đợi | Tiến độ và danh sách đã nhận còn nguyên. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SAVE-04 — File save hỏng không làm crash

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R35 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | File data.ss bị ghi rác |
| Dữ liệu test | 10 byte rác |
| Các bước | 1) Ghi rác vào data.ss. 2) Nạp Main. |
| Kết quả mong đợi | Game vào Menu với save mới, không crash/exception không bắt được. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SAVE-05 — File save thiếu: tạo mới

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R35 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Không có data.ss |
| Dữ liệu test | — |
| Các bước | 1) Xoá data.ss. 2) Nạp Main. |
| Kết quả mong đợi | Tạo save mặc định (xem TC-BOOT-02). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-SAVE-06 — Thoát giữa trận không hỏng save / không mở khoá

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R36 |
| Kỹ thuật thiết kế | Chuyển trạng thái |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi level 1 (mở level 1) |
| Dữ liệu test | — |
| Các bước | 1) Vào level 1. 2) Chơi 10 s. 3) Rời trận (nạp lại scene như thoát app). 4) Đọc save. |
| Kết quả mong đợi | mapLevelIndices không đổi; tiền không đổi; save đọc được. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Âm thanh (AUDIO)

### TC-AUDIO-01 — Nhạc menu phát

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R37 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Menu |
| Dữ liệu test | — |
| Các bước | 1) Đọc musicSource.isPlaying và clip. |
| Kết quả mong đợi | Đang phát clip Main Menu BG1/BG2. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-AUDIO-02 — Nhạc trong trận phát

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R37 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Đang chơi |
| Dữ liệu test | — |
| Các bước | 1) Vào level 1. 2) Đọc musicSource. |
| Kết quả mong đợi | Đang phát clip Ingame BG1/BG2. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-AUDIO-03 — Nhạc boss phát khi boss xuất hiện

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R37 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Đang đánh boss |
| Dữ liệu test | — |
| Các bước | 1) Khi boss active, đọc musicSource.clip. |
| Kết quả mong đợi | Clip = EntityBattle. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-AUDIO-04 — SFX bắn, trúng, nổ, thắng, thua có phát

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R37 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Cao |
| Điều kiện trước | Chơi tới Win và Lose |
| Dữ liệu test | — |
| Các bước | 1) Mỗi frame đọc các AudioSource SFX đang phát. 2) Tập hợp tên clip. |
| Kết quả mong đợi | Có Pistol/Laser (bắn), Hit, Destroy, Victory (thắng), Defeat (thua). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-AUDIO-05 — Mọi hằng số âm thanh có clip

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R37 |
| Kỹ thuật thiết kế | Phân vùng tương đương |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | — |
| Dữ liệu test | Tags.* âm thanh |
| Các bước | 1) Duyệt hằng Tags; tra trong AudioManager.musicSound/sfxSound. |
| Kết quả mong đợi | Không có tên nào thiếu clip (liệt kê những tên im lặng nếu có). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Hiển thị (DISP)

### TC-DISP-01 — Chữ TMP đều có font hợp lệ

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R38 |
| Kỹ thuật thiết kế | Smoke |
| Mức ưu tiên | Cao |
| Điều kiện trước | Scene Main |
| Dữ liệu test | Tất cả TMP_Text kể cả đang tắt |
| Các bước | 1) Quét TMP_Text trong scene. 2) Đếm font null/thiếu/mặc định (LiberationSans). |
| Kết quả mong đợi | Không có font null; không có chữ rơi về LiberationSans do font thiếu. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-DISP-02 — Không có ô trắng (Image không sprite) ở các màn hình chính

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R38 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Các panel mở lần lượt |
| Dữ liệu test | Open, Map, Quest, Achievement, Upgrade, Setting, InGame, Win, Lose |
| Các bước | 1) Mở từng panel. 2) Quét Image active có sprite null và alpha > 0 (loại trừ Image đóng vai trò nền/mask). |
| Kết quả mong đợi | Danh sách Image không sprite; mỗi cái phải là nền cố ý. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-DISP-03 — Không có material hồng (shader lỗi)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R38 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Trong trận có boss |
| Dữ liệu test | — |
| Các bước | 1) Quét Renderer active: shader không hỗ trợ / InternalErrorShader. |
| Kết quả mong đợi | Không có Renderer hồng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-DISP-04 — Đối chiếu MissingArt_Report: sprite người chơi và boss

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R38 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Menu và trận |
| Dữ liệu test | — |
| Các bước | 1) Đọc SetImagePlayer.playerImages, sprite các cấp Star, sprite boss. 2) Chụp ảnh. |
| Kết quả mong đợi | Không có sprite null cho các thực thể đang dùng. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-DISP-05 — Chụp ảnh từng màn hình để xem bằng mắt

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R38 |
| Kỹ thuật thiết kế | Smoke |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | — |
| Dữ liệu test | Mọi panel |
| Các bước | 1) Chụp màn hình từng panel và cảnh trận/boss. |
| Kết quả mong đợi | Ảnh được lưu; đánh giá thủ công bố cục/chữ/ảnh. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Thủ công |
| Bằng chứng | — |

## Bản phát hành (REL)

### TC-REL-01 — Nút/bảng Cheat có lộ ra người chơi không

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R39 |
| Kỹ thuật thiết kế | Đoán lỗi (error guessing) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Menu, UpgradePanel, trận |
| Dữ liệu test | — |
| Các bước | 1) Quét GameObject active có CheatUI/CheatEntity/GodSpawn hoặc tên chứa 'cheat'. 2) Kiểm tra nút cheat trong UpgradePanel. |
| Kết quả mong đợi | Không có nút/bảng Cheat hiển thị trong bản phát hành. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-REL-02 — Firebase/Facebook/Analytics không gây lỗi khi khởi động

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R40 |
| Kỹ thuật thiết kế | Phi chức năng |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | Máy dev có mạng; không ép được offline |
| Dữ liệu test | — |
| Các bước | 1) Chạy 30 s, đọc log tìm exception/cảnh báo Firebase, Facebook. 2) Rà code khởi tạo. |
| Kết quả mong đợi | Không exception không bắt; không treo. (Không mô phỏng được 'không mạng' bằng script — xem giới hạn.) |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động + thủ công |
| Bằng chứng | — |

## Build Windows (BUILD)

### TC-BUILD-01 — Build Windows64 biên dịch được

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R41 |
| Kỹ thuật thiết kế | Smoke |
| Mức ưu tiên | Cao |
| Điều kiện trước | Unity CLI, thư mục ngoài repo |
| Dữ liệu test | -buildWindows64Player |
| Các bước | 1) Chạy Unity batchmode build. |
| Kết quả mong đợi | Build thành công, có file .exe. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-BUILD-02 — Chạy bản build 2 phút không crash

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R41 |
| Kỹ thuật thiết kế | Smoke |
| Mức ưu tiên | Cao |
| Điều kiện trước | Có .exe |
| Dữ liệu test | -logFile |
| Các bước | 1) Chạy .exe 120 s. 2) Đọc log. |
| Kết quả mong đợi | Không crash; log không có exception ở menu. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Hiệu năng (PERF)

### TC-PERF-01 — Thời gian frame ở menu

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R42 |
| Kỹ thuật thiết kế | Phi chức năng |
| Mức ưu tiên | Thấp |
| Điều kiện trước | Menu 10 s |
| Dữ liệu test | — |
| Các bước | 1) Đo deltaTime 600 frame. |
| Kết quả mong đợi | Trung bình ≤ 33 ms. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-PERF-02 — Thời gian frame trong trận (từ các lần bot chơi)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R42 |
| Kỹ thuật thiết kế | Phi chức năng |
| Mức ưu tiên | Cao |
| Điều kiện trước | Bot chơi level 1..10 |
| Dữ liệu test | — |
| Các bước | 1) Đo unscaledDeltaTime trung bình và tệ nhất mỗi lần chơi. |
| Kết quả mong đợi | Trung bình ≤ 33 ms; tệ nhất < 200 ms (loại trừ khung nạp scene). |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

## Hồi quy A–F (REG)

### TC-REG-A — Hồi quy A: boss xuất hiện ở các level

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R43, R15 |
| Kỹ thuật thiết kế | Hồi quy |
| Mức ưu tiên | Cao |
| Điều kiện trước | Chạy từ TC-PLAY |
| Dữ liệu test | level 1..10 |
| Các bước | 1) Lấy thời điểm boss từ các lần bot chơi. |
| Kết quả mong đợi | Boss xuất hiện ở mọi level đã chơi, không exception. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-REG-B — Hồi quy B: pool boss thiếu → SpawnUnit tự dựng lại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R43 |
| Kỹ thuật thiết kế | Hồi quy + Hộp trắng (kiểm tra mức thành phần) |
| Mức ưu tiên | Cao |
| Điều kiện trước | Đang chơi level 1 |
| Dữ liệu test | Xoá pool Boss |
| Các bước | 1) Xoá pool Boss khỏi ObjectPool. 2) Gọi SpawnUnit(Boss) (private, phản chiếu). 3) Đọc log và BaseBoss. |
| Kết quả mong đợi | Có log lỗi rõ ràng; boss vẫn được tạo; không NullReferenceException. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-REG-C — Hồi quy C: phase boss ở 150–180 s (dữ liệu + đo thực)

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R43, R14 |
| Kỹ thuật thiết kế | Hồi quy + Giá trị biên |
| Mức ưu tiên | Cao |
| Điều kiện trước | — |
| Dữ liệu test | timeToTrigger phase cuối của DataStage-1..10; mốc 179/180/181 s |
| Các bước | 1) Đọc dữ liệu stage. 2) Chạy 1 trận: tại gameTimer 179, 180, 181 ghi currentStageIndex và boss. |
| Kết quả mong đợi | Phase cuối ∈ [150,180]; ở 179 s chưa boss; ≥ mốc có boss. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-REG-D — Hồi quy D: bảng chỉ số Star, ngưỡng mass, HP boss

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R43, R17, R21 |
| Kỹ thuật thiết kế | Hồi quy |
| Mức ưu tiên | Cao |
| Điều kiện trước | — |
| Dữ liệu test | 5 cấp Star; 3 MiniBoss; 4 boss cuối |
| Các bước | 1) Đọc CharacterInfo.statLevels của Star: bulletDamage, bulletRate, massRequired. 2) Đọc baseHp boss. |
| Kết quả mong đợi | Damage 10/14/20/28/40; bulletRate 1/0.909/0.8/0.714/0.625; mass 0/250/750/1500/3000; boss HP 600/800/1000, boss cuối 1500, DeathStar 600. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-REG-E — Hồi quy E: đủ 10 bộ stage, mỗi bộ có Boss phase cuối

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R43, R09 |
| Kỹ thuật thiết kế | Hồi quy |
| Mức ưu tiên | Cao |
| Điều kiện trước | — |
| Dữ liệu test | DataStage-1..10; listMaps |
| Các bước | 1) StageSystem.listMaps.Count. 2) Mỗi bộ: số phase, maxNumber Boss =1, điều kiện KillBoss. |
| Kết quả mong đợi | listMaps = 10 phần tử đúng thứ tự; mọi bộ có phase boss cuối với KillBoss > 0. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

### TC-REG-F — Hồi quy F: không còn dấu xung đột .meta; font TMP gán lại

| Trường | Nội dung |
|---|---|
| Yêu cầu liên quan | R43, R38 |
| Kỹ thuật thiết kế | Hồi quy |
| Mức ưu tiên | Trung bình |
| Điều kiện trước | — |
| Dữ liệu test | Assets/**/*.meta |
| Các bước | 1) Quét '<<<<<<<' trong .meta. 2) Kiểm tra Fx_DangerZone nạp được. 3) Xem TC-DISP-01. |
| Kết quả mong đợi | Không còn .meta xung đột; font hợp lệ. |
| Kết quả thực tế | — |
| Trạng thái | **Chưa chạy** |
| Tự động/Thủ công | Tự động |
| Bằng chứng | — |

