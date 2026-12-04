# Kế hoạch kiểm thử client — Astral Nomad (Cosmic Battle Evolution)

Cấu trúc theo IEEE 829 (Test Plan) và ISO/IEC/IEEE 29119-3. Người lập: phiên test Claude (Sonnet 5.5), ngày 2026-12-05. Phiên bản được test: nhánh `claude/client-test-2bc71a`, tách từ `claude/workspace` tại commit `9b240598` ("Step F"). Cây game không bị sửa.

## 1. Mục tiêu
1. Kiểm tra toàn bộ chức năng client của game 2D mobile (chạy bản Windows/Editor) **như người chơi thật**, sau khi phiên sửa A–F đã cân lại boss, nhịp game, chỉ số và chapter 1.
2. Cung cấp tài liệu test dùng được cho mục 3.3 của đồ án (ca KT01–KT08 + ca bổ sung) và danh sách lỗi cho trước hạn nộp (Chủ nhật).
3. Chỉ **test và báo cáo**, không sửa game.

## 2. Phạm vi
### 2.1 Trong phạm vi
| Nhóm | Nội dung | Mã ca |
|---|---|---|
| Khởi động, save mới | Vào Main, tạo save mặc định | `TC-BOOT` |
| Tutorial | `TutorialStageSystem`, `TutorialLogic`, cờ `isIgnoreTutorial` | `TC-TUT` |
| Menu, chọn chapter/level | `OpenPanel`, `MapPanel`, `LevelItem` | `TC-MENU`, `TC-MAP` |
| Trạng thái game | Menu → InGame → Pause → Win/GameOver | `TC-STATE`, `TC-PAUSE` |
| Chơi chapter 1 level 1–10 | Bot không gian lận | `TC-PLAY` |
| Trong trận | Stardust, lên cấp, Level Up, vệ tinh, alien, DangerZone, boss, thắng/thua | `TC-COMB` |
| Nâng cấp, nhiệm vụ, thành tựu | `UpgradePanel`, `QuestSystem`, `AchivementManager` | `TC-UPG`, `TC-QUEST`, `TC-ACH` |
| Cài đặt, lưu/tải | `SettingPanel`, `AudioManager`, `SaveManager` | `TC-SET`, `TC-SAVE` |
| Âm thanh, hiển thị | `AudioManager`, TMP, Image/Renderer | `TC-AUDIO`, `TC-DISP` |
| Bản phát hành, build, hiệu năng | Cheat UI, Firebase/Facebook, build Windows, frame time | `TC-REL`, `TC-BUILD`, `TC-PERF` |
| Hồi quy A–F | Mỗi thay đổi của phiên sửa | `TC-REG` |

### 2.2 Ngoài phạm vi
- Server, backend, mua hàng, quảng cáo thật (game chạy offline phía client).
- Build Android/iOS (có thể đụng keystore), thiết bị cảm ứng thật, đa chạm (KT02 cần thiết bị).
- Chất lượng cảm nhận: cảm giác điều khiển, nghe âm thanh bằng tai, độ đẹp art.
- Chapter 2 và 3: chỉ kiểm tra chọn màn và hiển thị; gameplay dùng chung bộ stage chapter 1 (giới hạn đã biết của phiên sửa).
- Hiệu năng thiết bị di động thật.

## 3. Môi trường
| Mục | Giá trị |
|---|---|
| Engine | Unity 6000.3.9f1 (`D:\Unity\Unity editor\Installs location\6000.3.9f1\Editor\Unity.exe`) |
| Hệ điều hành | Windows 11 Home 10.0.26300 |
| Chế độ chạy | PlayMode test, **batchmode có đồ hoạ** (không `-nographics`) để chụp màn hình; Game view mặc định của test runner |
| Công cụ test | Unity Test Framework (NUnit, `[UnityTest]`), asmdef riêng; mã bot đặt tạm trong `Assets/Tests/ClientTest/` |
| Nhánh / thư mục | `claude/client-test-2bc71a`, worktree `.claude/worktrees/client-test-2bc71a` (không dùng thư mục `-A01-claude` của phiên sửa) |
| Save | PlayerPrefs `HKCU\Software\SVPlanetOracleIsolation\CB-A01-20261010` và `persistentDataPath/data.ss`; **sao lưu trước, khôi phục sau** |
| Tốc độ | Level 1 chạy tốc độ thật (`timeScale` mà game đặt: HUDSystem gọi `SpeedUp(1.2)` nên là 1.2); level 2–10 chạy `timeScale` 3 (ghi rõ trong báo cáo) |

## 4. Dữ liệu test
| Bộ | Cách tạo | Dùng cho |
|---|---|---|
| D0 save mới | xoá `data.ss`, xoá PlayerPrefs `__CurrentTutorialStep`, `musicOn`, `sfxOn` | BOOT, TUT, MAP-01/03, E2E |
| D1 tiến độ | ghi `mapLevelIndices`, `mapIndex` vào `SaveState` rồi `Save()` và nạp lại scene | MAP, MENU, STATE |
| D2 tiền/nâng cấp | ghi `ownedDarkMatter`, `*UpgradeLv` | UPG, SAVE |
| D3 quest | ghi `questSavedData.lstCounterData/lstClaimedQuestIds` | QUEST |
| D4 file hỏng | ghi byte rác vào `data.ss` | SAVE-04 |
| Dữ liệu cứng | ScriptableObject trong `Assets/Data/**` (chỉ đọc, **không ghi khi chạy**) | REG, COMB |

Dữ liệu thiết lập (D1–D4) là **thiết lập điều kiện trước**, không phải thao tác của bot. Một số ca hộp trắng (`TC-COMB-02/03/06/12/13/14/15`, `TC-REG-B`) đặt trực tiếp khối lượng, HP hoặc gọi hàm nội bộ; chúng được đánh dấu "hộp trắng/ca mức trạng thái" và **không dùng cho bot chơi chapter 1**.

## 5. Chiến lược và kỹ thuật thiết kế
| Kỹ thuật (ISTQB) | Áp dụng |
|---|---|
| Phân vùng tương đương (EP) | Chapter mở/khoá, level mở/khoá, loại nâng cấp, loại âm thanh |
| Giá trị biên (BVA) | Ngưỡng khối lượng 249/250/251 và 2999/3000; HP boss maxHp-1/maxHp; HP boss 51%/50%/49%; mốc phase 179/180/181 s; level 0/9/10, chỉ số vượt danh sách; tiền price-1/price/price+1; mass thưởng 9/10/11 |
| Chuyển trạng thái (ST) | Sơ đồ ở mục 5.1; mỗi cạnh ≥ 1 ca (`TC-STATE`) |
| Bảng quyết định (DT) | Mở khoá level (`TC-MAP-07..10`), nhận thưởng quest (`TC-QUEST-03`) |
| Use case / E2E (UC) | Chơi chapter 1 (`TC-PLAY`), tutorial, bảng Level Up |
| Hồi quy (REG) | `TC-REG-A..F` |
| Smoke và phi chức năng | `TC-BOOT`, `TC-DISP`, `TC-BUILD`, `TC-PERF` |
| Đoán lỗi (EG) | Pause rồi thoát, thua khi bảng Level Up mở, save hỏng, nút Cheat, Lose panel |

### 5.1 Sơ đồ trạng thái game (`GameState`) và cạnh cần phủ
```
Menu ──Play/level──▶ InGame ──Setting──▶ Pause ──Continue──▶ InGame
                       │                   │
                       │                   └──Save&Exit──▶ (nạp lại scene) ▶ Menu     [cạnh sai: STATE-10]
                       ├──boss chết / hết phase──▶ Win ──Map──▶ Menu ; ──Next──▶ InGame
                       └──HP = 0──▶ GameOver ──Map──▶ Menu ; ──Replay──▶ InGame
InGame + bảng Level Up (timeScale 0) ──HP=0──▶ GameOver                                [cạnh sai: STATE-11]
```
| Cạnh | Ca |
|---|---|
| Menu → InGame | TC-STATE-01 |
| InGame → Pause | TC-STATE-02 |
| Pause → InGame | TC-STATE-03, TC-PAUSE-01..03 |
| InGame → Win | TC-STATE-04 |
| InGame → GameOver | TC-STATE-05 |
| Win → Menu / InGame (Next) | TC-STATE-06, TC-STATE-09 |
| GameOver → Menu / InGame (Replay) | TC-STATE-07, TC-STATE-08 |
| Pause → thoát | TC-STATE-10 |
| Level Up + thua / Level Up + Setting | TC-STATE-11, TC-STATE-12 |

## 6. Cách test "như người chơi thật" và quy tắc chống gian lận
- Bấm nút bằng **EventSystem** (`ExecuteEvents.pointerClickHandler`), tôn trọng `interactable`; không dùng `Button.onClick.Invoke()` cho nút khoá.
- Di chuyển bằng cách gửi `PointerEventData` vào `Joystick` (`OnPointerDown`/`OnDrag`/`OnPointerUp`) — đúng đường `Player.FixedUpdate` đọc `joystick.Direction`.
- Bot **không**: bất tử, dùng `CheatEntity`/`GodSpawn`, sửa chỉ số hay data, dịch chuyển người chơi, ghi vào ScriptableObject khi chạy.
- Bot chọn thẻ Level Up bằng cách bấm nút thẻ qua EventSystem.
- Chụp ảnh mỗi ca vào `Reports/ClientTest/<mã-ca>/`; log Unity lưu ở `Reports/ClientTest/logs/`.

## 7. Tiêu chí bắt đầu và kết thúc
### 7.1 Bắt đầu (entry)
- Commit "Step F" đã có trên `claude/workspace` và nhánh test đã `merge --ff-only` (đúng bản mới nhất).
- Dự án biên dịch không có `error CS`; không còn Unity.exe nào mở thư mục `...-A01-claude`.
- Save và PlayerPrefs của người dùng đã được sao lưu.

### 7.2 Kết thúc (exit)
- 100% ca ưu tiên **Cao** đã được chạy (hoặc ghi rõ lý do "Không test được").
- Không còn lỗi mức **Chặn** chưa được báo cáo; mỗi lỗi có `BUG-xx` kèm cách tái hiện và bằng chứng.
- Bao phủ yêu cầu: mỗi yêu cầu có ≥ 1 ca và ≥ 1 ca đã chạy (trừ yêu cầu bị giới hạn môi trường).
- Tỉ lệ Đạt báo cáo trung thực; không hạ ngưỡng để "xanh".
- Đạt/không đạt tiêu chí kết thúc được đánh giá trong `Reports/ClientTest_Report.md`.

### 7.3 Tạm dừng / tiếp tục
Dừng test nếu game không nạp được scene Main hoặc Unity crash khi vào PlayMode; tiếp tục sau khi ghi `BUG` Chặn và (nếu cần) dùng tiến độ save để đi tiếp (ghi rõ đã mở khoá).

## 8. Sản phẩm bàn giao
`Brief.md`, `TestPlan.md`, `Requirements.md`, `TestCases.md`, `TestCases.csv`, `Traceability.md`, `Reports/ClientTest_Report.md`, ảnh `Reports/ClientTest/<mã-ca>/`, log `Reports/ClientTest/logs/`, mã nguồn test `Reports/ClientTest/source/`, `BUG-xx` trong báo cáo, bảng ánh xạ KT01–KT08.

## 9. Rủi ro và giới hạn của test tự động
| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Hai Unity dùng chung save (cùng công ty/sản phẩm) | Cao | Kiểm tra process trước khi chạy, sao lưu/khôi phục save và registry |
| Bot kém → thua dù game cân đối | Cao | Ghi rõ đây là bot đơn giản; đánh giá độ khó dựa trên cả HP thấp nhất, thời gian sống; thua cả 2 lần → "kẹt ở level n" |
| Chạy tốc độ ×3 làm sai lệch vật lý/độ khó | Trung bình | Level 1 chạy tốc độ thật để đối chiếu; ghi rõ tốc độ từng lần chạy |
| Asset import đổi file ngoài phạm vi | Trung bình | Revert đúng tên sau khi Unity thoát; không commit |
| Mã game ở Assembly-CSharp không tham chiếu được từ asmdef | Trung bình | Bot nằm trong Assembly-CSharp (tạm thời), asmdef chỉ làm cổng NUnit |
| Test ép Firebase offline không thực hiện được bằng script | Thấp | Rà code + log, nêu giới hạn |
| PlayMode trong Editor khác bản build | Thấp | `TC-BUILD-02` chạy bản build |

Giới hạn cố hữu: không kiểm được cảm giác điều khiển, nghe âm thanh thật, độ đẹp art, UI trên điện thoại, đa chạm, hiệu năng thiết bị thật; kiểm tra âm thanh chỉ biết nguồn phát có chạy và clip nào.

## 10. Tham chiếu mã nguồn chính
`StageSystem`, `GameManager`, `HUDSystem`, `OpenPanel`, `MapPanel`, `LevelItem`, `InGamePanel`, `WinPanel`, `LosePanel`, `SettingPanel`, `LevelBattleSystem`/`PanelLevelUp`, `Player`, `Character`, `UpdateStatusCharacter`, `BaseBoss`, `SolarLaserAbility`, `QuestSystem`/`QuestUI`, `AchivementManager`, `UpgradePanel`/`UpgradeCard`, `SaveManager`/`SaveState`, `AudioManager`.
