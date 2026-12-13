# Báo cáo kiểm thử client — Astral Nomad (chapter 1)

Ngày chạy: 2026-12-05. Nhánh `claude/client-test-2bc71a` (đã merge `claude/workspace` tới commit `41c2777d`). Unity 6000.3.9f1, chạy PlayMode bằng dòng lệnh trong cửa sổ Editor thật (không `-nographics`), Windows 11. Người thực hiện: Claude (kiểm thử viên tự động) theo `Reports/ClientTest/Brief.md`. **Chỉ kiểm thử và báo cáo, không sửa game.**

## 1. Tóm tắt

- **109 test case** đã chạy: **85 Đạt, 19 Không đạt, 1 Bị chặn, 4 Không test được** (78% đạt; số liệu sau khi sửa lỗi, mục 15; lần chạy đầu: 76/27/2/4). Tài liệu: `TestPlan.md`, `Requirements.md`, `TestCases.md`/`.csv`, `Traceability.md` trong `Reports/ClientTest/`.
- Có **13 lỗi game (BUG-01…BUG-13)** và 3 phát hiện về cân bằng/độ khó (F-01…F-03). Nghiêm trọng nhất: **không build được bản player** (BUG-01), **game không có nhạc nào** vì 5 mục âm thanh nền không gán clip (BUG-02), **thưởng khi thua cộng gấp đôi số hiển thị** (BUG-04), **Pause→Continue kẹt trạng thái Pause** (BUG-03).
- Các sửa A–F của phiên sửa **đều giữ được trong chơi thật**: boss ra đúng 180 s (level 1–9) và 150 s (level 10), `listMaps` = 10, DataStage-1..10 nạp đúng, 5 mục cân bằng Star/boss đúng bảng, pha nổi giận kích hoạt (boss L1 xuống dưới 50% máu lúc 55,7 s sau khi vào phase boss), không còn NullReference ở `SpawnUnit`.
- **Chơi thật bằng bot (21 lần, 10 level):** bot v2 thắng level 1–9 (16/18 lần) nhưng **thua cả 2 lần ở level 10 (Solar Eater)**; chưa lần nào đi hết chapter 1. Chi tiết mục 4.
- Chưa test được: thiết bị cảm ứng thật (KT02), build/chạy Windows (build hỏng), tutorial đầy đủ (bot chưa làm được), thị giác của một số màn (cần xem tay), các sự kiện phụ thuộc mạng.

> **Giới hạn quan trọng:** bot là một chương trình đơn giản (né địch, ăn Stardust, bám boss, chọn thẻ đầu tiên, bấm Consume khi máu < 55%). Kết quả thắng/thua phản ánh *độ khó với bot này*, không phải với người chơi thật. Đề nghị người chơi thật chơi thử level 1, 5 và 10 trước khi kết luận về cân bằng.

## 2. Phạm vi, môi trường, cách làm

- Công cụ: `[UnityTest]` (NUnit) chạy trong Unity; bot điều khiển **joystick qua `PointerEventData`** và bấm mọi nút qua **`EventSystem`/`onClick`** (nút không `interactable` không bấm được). Không dùng chế độ bất tử, không `CheatEntity`/`GodSpawn`, không sửa chỉ số/dữ liệu/ScriptableObject lúc chạy, không dịch chuyển.
- **Tốc độ:** level 1 chạy ở tốc độ gốc của game (HUDSystem đặt 1,2×); **level 2–10 chạy `Time.timeScale = 3`** để rút ngắn thời gian. Giới hạn 12 phút game/lần (không lần nào chạm giới hạn). Hai lần chạy chính thức mỗi level.
- **Mở khoá level bằng save:** mỗi lần chạy bắt đầu từ save mới với level đó đã mở sẵn (không tích luỹ nâng cấp), vì vậy **không có lần nào đi tuần tự từ level 1**; điều này được nêu rõ ở TC-PLAY-E2E. Chạy ở Editor, nên số khung hình không đại diện cho điện thoại.
- **Ca can thiệp trạng thái (đánh dấu rõ):** TC-COMB-12/13 (đặt HP boss, hộp trắng), TC-COMB-02..04 (đặt khối lượng để kiểm tra ngưỡng), và **"kịch bản boss tách riêng – có can thiệp trạng thái"** (mục 5): vào level 1/5/10 rồi gọi `StageSystem.SetStageIndex(<phase boss>)` (cùng lời gọi `NextStage` dùng), người chơi giữ nguyên cấp 1, không bất tử, không sửa data.
- Save của người dùng (`data.ss`) đã được sao lưu và sẽ được khôi phục; registry `HKCU\Software\SVPlanetOracleIsolation\CB-A01-20261010` không tồn tại trước khi test nên không có gì để sao lưu. Sai lệch so với plan: nhánh test dùng `merge` (không `--ff-only`) để lấy commit cuối của phiên sửa theo yêu cầu của phiên điều phối.

## 3. Kết quả theo nhóm

Bảng tổng hợp theo nhóm nằm ở đầu `TestCases.md`; truy vết yêu cầu ở `Traceability.md`.

| Nhóm | Đạt | Không đạt | Bị chặn | Không test được |
|---|---:|---:|---:|---:|
| ACH | 0 | 1 | 0 | 1 |
| AUDIO | 1 | 4 | 0 | 0 |
| BOOT | 2 | 0 | 0 | 0 |
| COMB | 14 | 1 | 0 | 2 |
| DISP | 2 | 2 | 0 | 1 |
| MAP | 10 | 0 | 0 | 0 |
| MENU | 5 | 2 | 0 | 0 |
| PAUSE | 1 | 2 | 0 | 0 |
| PERF | 2 | 0 | 0 | 0 |
| QUEST | 5 | 1 | 0 | 0 |
| REG | 5 | 1 | 0 | 0 |
| REL | 2 | 0 | 0 | 0 |
| SAVE | 6 | 0 | 0 | 0 |
| SET | 3 | 1 | 0 | 0 |
| STATE | 11 | 1 | 0 | 0 |
| TUT | 1 | 0 | 1 | 0 |
| UPG | 5 | 0 | 0 | 0 |
| PLAY | 1 | 10 | 0 | 0 |
| BUILD | 0 | 1 | 1 | 0 |

### 3.1 Lịch sử chạy (minh bạch)

| Lần chạy | Số ca | Đạt | Không đạt | Bị chặn | Không test được |
|---|---:|---:|---:|---:|---:|
| Lần 1 — bộ test chưa tìm được `OpenPanel` (lỗi của bộ test) | 96 | 18 | 62 | 10 | 6 |
| Lần 2 — sau khi sửa lỗi bộ test #1 (tìm OpenPanel) | 96 | 63 | 24 | 3 | 6 |
| Lần 3 — sau khi chạy lại COMB/UPG/DISP/AUDIO/STATE | 96 | 67 | 20 | 3 | 6 |
| Lần 4 — bot v2 + bộ dò ô trắng tinh chỉnh | 96 | 69 | 19 | 2 | 6 |
| **Cuối cùng (gộp 96 ca tự động + 13 ca suy ra từ bot/build)** | 109 | 76 | 27 | 2 | 4 |

Số liệu từng ca của lần 1 không còn (đã xoá để chạy lại); các lần 2–4 nằm ở `Reports/ClientTest/history/`. **Lỗi của bộ test (đã sửa, không tính là lỗi game)** được liệt kê ở cuối `TestCases.md` ("Thay đổi của bộ test"): không tìm thấy `OpenPanel` đặt sẵn trong scene; chụp ảnh bằng `WaitForEndOfFrame` làm treo ở batchmode; kỳ vọng sai cấp nâng cấp tối đa (Lv6, không phải Lv5); bộ đếm stage bị đặt lại khi sang phase; Consume làm sai tiền điều kiện của COMB-01; bộ dò ô trắng báo nhầm `Cloud`.

## 4. Chơi chapter 1 bằng bot

### 4.1 Bot v2 (kết quả chính thức — bấm Consume khi máu < 55%)

| Level | Boss | Tốc độ | Lần 1 | Lần 2 | Kết luận |
|---:|---|---|---|---|---|
| 1 | MiniBoss 1 | gốc ×1,2 | Thua; boss —; Star 1; HP min 3%; hạ 0; exc 0 | Thắng; boss 180 s; Star 2; HP min 50%; hạ 9; exc 2 | thắng 1/2 |
| 2 | MiniBoss 1 | ×3 | Thắng; boss 180 s; Star 2; HP min 42%; hạ 4; exc 0 | Thua; boss 180 s; Star 2; HP min 3%; hạ 7; exc 1 | thắng 1/2 |
| 3 | MiniBoss 1 | ×3 | Thắng; boss 180 s; Star 3; HP min 54%; hạ 17; exc 0 | Thắng; boss 180 s; Star 3; HP min 51%; hạ 18; exc 0 | thắng 2/2 |
| 4 | MiniBoss 1 | ×3 | Thắng; boss 180 s; Star 3; HP min 48%; hạ 16; exc 1 | Thắng; boss 180 s; Star 3; HP min 49%; hạ 23; exc 3 | thắng 2/2 |
| 5 | MiniBoss 2 | ×3 | Thắng; boss 180 s; Star 3; HP min 33%; hạ 16; exc 4 | Thắng; boss 180 s; Star 3; HP min 8%; hạ 19; exc 2 | thắng 2/2 |
| 6 | MiniBoss 2 | ×3 | Thắng; boss 180 s; Star 3; HP min 13%; hạ 32; exc 2 | Thắng; boss 180 s; Star 4; HP min 52%; hạ 28; exc 2 | thắng 2/2 |
| 7 | MiniBoss 2 | ×3 | Thắng; boss 180 s; Star 3; HP min 27%; hạ 30; exc 6 | Thắng; boss 180 s; Star 4; HP min 17%; hạ 39; exc 4 | thắng 2/2 |
| 8 | MiniBoss 2 | ×3 | Thắng; boss 180 s; Star 3; HP min 23%; hạ 24; exc 2 | Thắng; boss 180 s; Star 3; HP min 17%; hạ 14; exc 6 | thắng 2/2 |
| 9 | MiniBoss 2 | ×3 | Thắng; boss 180 s; Star 3; HP min 26%; hạ 47; exc 9 | Thắng; boss 180 s; Star 3; HP min 49%; hạ 38; exc 4 | thắng 2/2 |
| 10 | Solar Eater | ×3 | Thua; boss 150 s; Star 3; HP min 0%; hạ 30; exc 10 | Thua; boss 150 s; Star 3; HP min 1%; hạ 26; exc 3 | thắng 0/2 |

Cột `exc` là số `MissingReferenceException` thu được trong lần chạy (BUG-05). Lần chạy L1 lần 1 thua ở giây 17 trước khi bot dùng Consume (`consumePresses = 0`); đây là điểm yếu của bot, không phải bằng chứng về game.

### 4.2 Bot v1 (lịch sử — không bấm Consume) và lần bổ sung "lần 3 – có đo nguồn sát thương"

Bot v1 **thua 21/21 lần** trong 11–98 giây (cấp Star 1–2), (giây sống ghi bên dưới; không đối chiếu từng lần có tới boss hay không): L1/1 55 s, L1/2 61 s, L2/1 60 s, L2/2 72 s, L3/1 62 s, L3/2 95 s, L4/1 72 s, L4/2 58 s, L5/1 79 s, L5/2 11 s, L6/1 58 s, L6/2 49 s, L7/1 98 s, L7/2 36 s, L8/1 51 s, L8/2 57 s, L9/1 63 s, L9/2 73 s, L10/1 70 s, L10/2 49 s. Kết quả giữ nguyên ở `history/bot_v1/`.

**L1 lần 3 – có đo nguồn sát thương (bot v1, tốc độ gốc):** Thua, 90 s. Sát thương nhận (gán theo nguồn gần nhất khi máu giảm, mang tính tham khảo): `near:DestroyAlienFar/Default=65, drain:satellites=52, contact:EnemyChaser=7, near:BulletPlanet1/Default=5`. Số địch còn sống mỗi 10 s: `t10:EnemyShooter=2 | t20:EnemyShooter=1 | t30: | t40:EnemyChaser=3 | t50:EnemyChaser=3 | t60:EnemyChaser=3 | t70:EnemyChaser=2 | t80:EnemyChaser=1 | t90:`.

Gộp nguồn sát thương của các lần bot v1 có đo (L2–L10): **tiếp xúc EnemyChaser** và **hao máu định kỳ do vệ tinh** (`Player.UpdateSatelliteHealthLoss`, mỗi 2 s trừ tổng (cấp+1) các vệ tinh đang giữ — người chơi mới có 2 vệ tinh, tức ≈1 HP/s trên 100 HP) là hai nguồn lớn nhất; Shooter đóng góp ít trong phút đầu. Con số "gần nhất" có thể gán nhầm cho vùng scene `DestroyAlienFar` (một collider lớn không có script).

### 4.3 Chỉ số theo level (bot v2, 2 lần/level)

| Level | Thắng | Thời điểm boss (s) | Thời gian đánh boss (s, lần thắng) | Cấp Star max | Địch hạ TB | HP thấp nhất TB | Level-up TB | Frame TB (ms) | Exception |
|---:|---:|---|---|---:|---:|---:|---:|---:|---:|
| 1 | 1/2 | —, 180.0 | (gameSeconds ghi 0 do đồng hồ reset, không đo) | 2 | 4 | 27% | 0.5 | 16.7 | 2 |
| 2 | 1/2 | 180.2, 180.2 | (gameSeconds ghi 0 do đồng hồ reset, không đo) | 2 | 6 | 23% | 1.0 | 16.8 | 1 |
| 3 | 2/2 | 180.1, 180.2 | 12, 28 | 3 | 18 | 53% | 2.0 | 16.9 | 0 |
| 4 | 2/2 | 180.0, 180.1 | 15, 14 | 3 | 20 | 48% | 2.0 | 17.3 | 4 |
| 5 | 2/2 | 180.1, 180.2 | 20, 74 | 3 | 18 | 20% | 2.0 | 16.9 | 6 |
| 6 | 2/2 | 180.2, 180.0 | 95, 63 | 4 | 30 | 32% | 2.5 | 17.2 | 4 |
| 7 | 2/2 | 180.2, 180.1 | 78, 22 | 4 | 34 | 22% | 2.5 | 17.2 | 10 |
| 8 | 2/2 | 180.1, 180.3 | 49, 77 | 3 | 19 | 20% | 2.0 | 17.0 | 8 |
| 9 | 2/2 | 180.2, 180.0 | 53, 17 | 3 | 42 | 37% | 2.0 | 17.3 | 13 |
| 10 | 0/2 | 150.2, 150.3 | — | 3 | 28 | 1% | 2.0 | 17.3 | 13 |

Ghi chú: hai lần chạy chính thức của level 1 (lần 2) và level 2 (lần 1) được chạy trước khi sửa cách ghi `gameSeconds` nên thời gian đánh boss của hai lần thắng đó **không đo được** (không ước lượng). Từ level 3 trở đi thời gian đánh boss lấy từ `gameSeconds − bossAt`.

### 4.4 Nhận xét nhịp chơi và độ khó

- **Nhịp:** boss ra đúng mốc (180 s; level 10: 150 s). Bot v2 sống tới mốc boss ở 19/20 lần chạy level 1–10 (trừ L1 lần 1); thời gian đánh boss ở các lần thắng đo được là 12–95 s game (bảng 4.3). Mốc boss khớp mục tiêu "gặp boss trong 3 phút" của bước C.
- **F-01 (độ khó level 10):** người chơi cấp Star 3 thua Solar Eater (1500 HP, laser) cả 2 lần (boss còn nhiều máu). Trong kịch bản boss tách riêng, người chơi cấp 1 chỉ trụ 12 s và làm boss mất 2% máu. Cần người chơi thật xác nhận có chơi được không.
- **F-02 (phút đầu ở cấp 1):** bot v1 thua trong khoảng 1 phút ở mọi level; hao máu vệ tinh định kỳ + Chaser (xuất hiện từ ~40 s) làm người chơi mới không dùng Consume sẽ chết sớm. Nút Consume là cơ chế sống còn nhưng chỉ có hướng dẫn trong tutorial.
- **F-03 (khối lượng phần thưởng):** thưởng khi thắng = mass/10 và khi thua hiển thị mass/20 (cộng thực tế gấp đôi, xem BUG-04). Khối lượng tối đa 3000 → tối đa 300 Dark Matter/ván thắng; giá nâng cấp đầu tiên của Speed là 100.

## 5. Kịch bản boss tách riêng – có can thiệp trạng thái

Vào level 1, 5, 10, đợi 1 s rồi gọi `StageSystem.SetStageIndex(<chỉ số phase cuối>)`. Người chơi cấp 1 (không bất tử, không sửa data). Bot v2 đánh boss bình thường.

| Level | Boss (HP gốc) | Kết quả bot v2 | Trụ được (s) | Máu boss thấp nhất | Nổi giận (≤50% HP) | Cutscene/Arena | Kỹ năng/laser | Nguồn sát thương (gần nhất) |
|---:|---|---|---:|---:|---|---|---|---|
| 1 | MiniBoss_1 (600) | Thắng | 104,6 | 1.3% | có, ở 55.7 s | zoom 22, warning bật, arena tạo | 11 lần DoAbility, laser 0 lần quét | contact:Boss=40 |
| 5 | MiniBoss_2 (800) | Thua | 40,3 | 74.7% | chưa | zoom 22, warning bật, arena tạo | 3 lần DoAbility, laser 0 lần quét | contact:Boss=50, bullet-of:Boss=40 |
| 10 | SolarEaterBoss (1500) | Thua | 12,4 | 97.8% | chưa | zoom 22, warning bật, arena chưa tạo | 1 lần DoAbility, laser 33 lần quét | contact:Boss=50, laser=30, unattributed:scene-zone=10 |

Kết quả lần đầu của kịch bản này (bot v1, không Consume): thua sau 50 s / 32 s / 13 s, boss còn 57,6% / 88,6% / 97,7% máu (`history/bot_v1/boss_L*.json`).

Kết luận: cutscene (camera zoom ra 22), bảng cảnh báo boss, arena (khi người chơi trụ đủ lâu), chuyển trạng thái kỹ năng, laser của Solar Eater và pha nổi giận (boss L1 xuống ≤50% HP lúc 55,7 s) đều hoạt động. Không có exception nào trong code boss/StageSystem/ObjectPool. Nhạc boss không phát (BUG-02).

## 6. Danh sách lỗi

Mức độ: **Chặn** (không ship được) / **Cao** / **Trung bình** / **Thấp**. Tần suất: số lần gặp / số lần thử.

### BUG-01 — Không build được bản player Windows (và mọi nền tảng) (Chặn)

- **Cách tái hiện:** Mở project bằng Unity 6000.3.9f1; chạy `-batchmode -executeMethod ClientBuild.Windows` (BuildPipeline.BuildPlayer, scene trong EditorBuildSettings).
- **Hiện tượng / tần suất:** Build thất bại: CS0234 `using UnityEditor.U2D.Aseprite;` ở `Assets/Script/GameManager.cs:5` và `Assets/Script/UI/LosePanel.cs:6` (namespace chỉ có trong Editor). 1/1.
- **Ca liên quan:** TC-BUILD-01, TC-BUILD-02
- **Bằng chứng:** `Reports/ClientTest/logs/build_windows.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-02 — Game không có nhạc nền nào (menu, trong trận, boss) (Cao)

- **Cách tái hiện:** Vào game, mở menu hoặc bắt đầu level; đọc `AudioManager.musicSource`.
- **Hiện tượng / tần suất:** `AudioManager.musicSound` có đủ 5 mục (MainBG1, MainBG2, IngameBG1, IngameBG2, EntityBattle) nhưng **cả 5 không gán clip** → `PlayAlternatingMusic` return sớm. `musicSource.isPlaying = false`, `clip = null`. SFX thì có (18 mục, đủ bắn/trúng/nổ/thắng/thua). 4/4 lần.
- **Ca liên quan:** TC-AUDIO-01, 02, 03, 05
- **Bằng chứng:** `Reports/ClientTest/logs/unity-playmode.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-03 — Pause → Continue không trả `gameCurrentState` về `InGame` (kẹt `Pause`) (Trung bình)

- **Cách tái hiện:** Trong trận bấm Setting (Pause), bấm Continue; đọc `GameManager.gameCurrentState`.
- **Hiện tượng / tần suất:** Đồng hồ stage dừng/chạy đúng, người chơi điều khiển được, nhưng `gameCurrentState` vẫn là `Pause` sau Continue (5/5 vòng Pause/Continue ở PAUSE-01; 3/3 ca STATE-03, PAUSE-01, PAUSE-03). Trong 21 lần bot chơi (có 2 lần Pause ở PAUSE-02) game vẫn thắng/thua được, nhưng mọi logic phụ thuộc trạng thái có thể sai.
- **Ca liên quan:** TC-STATE-03, TC-PAUSE-01, TC-PAUSE-03
- **Bằng chứng:** `Reports/ClientTest/logs/unity-playmode.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-04 — Thua: tiền thưởng cộng thực tế gấp đôi số hiển thị (Trung bình)

- **Cách tái hiện:** Chơi tới khi chết với khối lượng 20 hoặc 100; so `ownedDarkMatter` trước/sau với số trên LosePanel.
- **Hiện tượng / tần suất:** Mass 20: cộng 2, hiển thị 1; mass 100: cộng 10, hiển thị 5 (mass/20 hiển thị, mass/10 cộng). Thắng thì đúng 1:1. Gợi ý nguyên nhân: `LosePanel.CalculateFinalReward` cộng `finalDisplayReward` (dòng gán đang bị comment). 3/3.
- **Ca liên quan:** TC-COMB-14 (đạt), TC-COMB-15
- **Bằng chứng:** `Reports/ClientTest/logs/unity-playmode.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-05 — `MissingReferenceException` lặp lại khi chơi: `EnemyShooter` đã huỷ nhưng vẫn bị truy cập (Trung bình)

- **Cách tái hiện:** Chơi bất kỳ level có Shooter, hạ một Shooter khi còn địch khác.
- **Hiện tượng / tần suất:** Stack: `BaseEnemy.ApplySeparation` → `TryGetSeparationBody` (`BaseEnemy.cs:144`) → `Behaviour.get_isActiveAndEnabled`. 59 lần trong 21 lần bot chơi (hầu hết lần chạy có 1–10). Game không crash, nhưng một phần logic tách địch bị bỏ. Ngoài ra thấy `MissingReferenceException` của `UnityEngine.UI.Image` ở QUEST-03 và PAUSE-03.
- **Ca liên quan:** TC-PLAY-Lxx, TC-COMB-01, TC-REG-C
- **Bằng chứng:** `Reports/ClientTest/logs/v2_play_5_1.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-06 — Nút Thành tựu (Achievement) ẩn ở menu, không vào được màn Thành tựu (Trung bình)

- **Cách tái hiện:** Mở menu chính; nút `achieBtn` không hiện (menu chỉ có Quest, Play, Upgrade).
- **Hiện tượng / tần suất:** Không thể mở `AchivementPanel` qua UI nên TC-ACH-01/MENU-04 không đạt (có thể là cố ý ẩn; cần chủ dự án xác nhận). 3/3.
- **Ca liên quan:** TC-MENU-01, TC-MENU-04, TC-ACH-01
- **Bằng chứng:** `Reports/ClientTest/Reports/ClientTest/TC-BOOT-01/menu.png` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-07 — Nhiệm vụ ngày: sang ngày mới tiến độ về 0 nhưng cờ "đã nhận" không bị xoá (Trung bình)

- **Cách tái hiện:** Đặt ngày đăng nhập là hôm qua với quest đã nhận, mở QuestPanel.
- **Hiện tượng / tần suất:** Sau sang ngày mới: AbsorbStardust = 0 nhưng `lstClaimedQuestIds` vẫn chứa quest; nút nhận không tương tác → nhiệm vụ ngày không nhận lại được ở ngày kế tiếp. 3/3.
- **Ca liên quan:** TC-QUEST-05
- **Bằng chứng:** `Reports/ClientTest/logs/unity-playmode.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-08 — Nút Next sau khi thắng ném `NullReferenceException` ở `StageSystem.StartGame` (không ổn định) (Trung bình)

- **Cách tái hiện:** Thắng level 1, bấm Next (`nextchaterBtn`).
- **Hiện tượng / tần suất:** `StageSystem.cs:227` (`_tutorialStageSystem` null khi scene nạp lại) → về Menu thay vì vào level 2. Gặp ở lần chạy 2 và 3, không gặp ở lần 4: **2/3 lần**. Có thể do thứ tự `Start()` giữa `GameManager` và `StageSystem`.
- **Ca liên quan:** TC-STATE-09
- **Bằng chứng:** `Reports/ClientTest/history/run2_results, history/run3_results` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-09 — Mở Setting với `LanguageCount` ngoài miền (3) ném `ArgumentOutOfRangeException` (Thấp)

- **Cách tái hiện:** Ghi save có `LanguageCount = 3` (chỉ có 3 locale, chỉ số hợp lệ 0..1 theo mã), mở Setting.
- **Hiện tượng / tần suất:** Exception khi mở panel; panel vẫn mở. Chỉ xảy ra khi save bị sửa/hỏng. 1/1.
- **Ca liên quan:** TC-SET-04
- **Bằng chứng:** `Reports/ClientTest/logs/unity-playmode.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-10 — `Consume2.png.meta` vẫn còn dấu xung đột merge (Thấp)

- **Cách tái hiện:** Mở file `Assets/Sprites/Remake/Ingame/Consume2.png.meta`.
- **Hiện tượng / tần suất:** Dòng 96, 97, 137 còn `<<<<<<<<`, `========`, `>>>>>>>>` (8 ký tự). Bước F chỉ dọn dấu 7 ký tự. Unity vẫn import nên chưa lỗi nhìn thấy được. 1/1.
- **Ca liên quan:** TC-REG-F
- **Bằng chứng:** `Reports/ClientTest/logs/unity-playmode.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-11 — Renderer `FX_bullet_Boss` có material null (hồng/vô hình) (Thấp)

- **Cách tái hiện:** Đánh boss; quét Renderer active.
- **Hiện tượng / tần suất:** Một Renderer của đạn boss không có material hợp lệ. 1/1 (tìm thấy trong phiên quan sát boss).
- **Ca liên quan:** TC-DISP-03
- **Bằng chứng:** `Reports/ClientTest/logs/unity-playmode.log` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-12 — 91/242 chữ TMP dùng font mặc định LiberationSans (Thấp)

- **Cách tái hiện:** Quét `TMP_Text` trong scene Main.
- **Hiện tượng / tần suất:** Không có font null (phiên sửa đã gán lại), nhưng 91 chữ rơi về LiberationSans SDF thay vì font thiết kế (bahnschrift/Fira). Có thể sai kiểu chữ, cần xem bằng mắt.
- **Ca liên quan:** TC-DISP-01
- **Bằng chứng:** `Reports/ClientTest/Reports/ClientTest/TC-DISP-01/` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

### BUG-13 — Fx_DangerZone luôn active, không thấy vùng cảnh báo trong trận boss (Thấp)

- **Cách tái hiện:** Chơi tới boss; quét `Fx_DangerZone`; xem ảnh chụp.
- **Hiện tượng / tần suất:** Object active cả khi chưa có boss; ảnh chụp trận boss không thấy vùng đỏ. Chưa kết luận được là lỗi hiển thị hay thiết kế; cần mắt người.
- **Ca liên quan:** TC-COMB-09
- **Bằng chứng:** `Reports/ClientTest/Reports/ClientTest/PLAY-L10-a1/` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)

Ghi chú: BUG-13 và BUG-12 cần xác nhận bằng mắt; BUG-06 có thể là cố ý.

## 7. Đối chiếu KT01–KT08 (Bảng 3.3 đồ án)

| Mã | Nội dung | Ca đã chạy | Kết quả | Ghi chú |
|---|---|---|---|---|
| KT01 | Tutorial từ save mới | TC-TUT-01 (Đạt), TC-TUT-02 (Bị chặn) | Chưa hoàn tất | Cờ bỏ qua tutorial hoạt động; bot chưa làm được các bước tutorial (dừng ở step 0) → cần chạy tay |
| KT02 | Joystick, đa chạm | Đường joystick bằng `PointerEventData` qua bot (mọi lần chơi) | Chưa test trên thiết bị | Mô phỏng bằng EventSystem điều khiển được người chơi; đa chạm và thả tay trên cảm ứng thật chưa kiểm |
| KT03 | Thu Stardust, mỗi mảnh một lần | TC-COMB-01 (Đạt) | Đạt | Δquest = Δmass |
| KT04 | Vệ tinh, thôn phệ | TC-COMB-07 (Đạt) | Một phần | Liên kết vệ tinh quan sát được; bot v2 bấm Consume 3–6 lần/lần chơi nhưng chưa đo HP/khối lượng trước-sau từng lần |
| KT05 | Thẻ HP | TC-COMB-06 (Đạt) | Đạt | MaxHp 100→105, HP hiện tại 60→63 |
| KT06 | Ngưỡng bộ đếm, mốc thời gian | TC-COMB-02 (Đạt), TC-COMB-03 (Đạt), TC-REG-C (Đạt) | Đạt | 249/250/251 → 0/1/1; boss ở 180,0–180,2 s |
| KT07 | Thắng, thua, replay, màn kế | TC-COMB-14 (Đạt), TC-COMB-15 (Không đạt), TC-COMB-16 (Đạt), TC-STATE-05 (Đạt), TC-STATE-09 (Đạt) | Một phần | Thắng đúng; thua đúng trạng thái nhưng thưởng sai (BUG-04); Next không ổn định (BUG-08); nhạc đúng nhánh không đạt (BUG-02) |
| KT08 | Nhận thưởng, tắt mở lại, nhận lần hai | TC-QUEST-03 (Đạt), TC-QUEST-04 (Đạt), TC-SAVE-03 (Đạt) | Đạt | Chỉ nhận một lần; sau tải lại vẫn bị chặn |

## 8. Hồi quy các sửa A–F

| Bước | Ca | Kết quả |
|---|---|---|
| A/B/C | A/B/C: boss ra ở mọi level | Đạt |
| B | B: pool boss bị xoá vẫn sinh boss, log rõ ràng | Đạt |
| C/E | C/E: thời điểm boss | Đạt |
| D | D: chỉ số Star, HP boss, nổi giận | Đạt |
| E | E: 10 stage, thứ tự, KillBoss | Đạt |
| F | F: .meta xung đột, font, Fx_DangerZone | Không đạt |

Ngoại lệ: TC-REG-F không đạt vì `Consume2.png.meta` còn dấu xung đột 8 ký tự (BUG-10); các phần còn lại của F (font không null, instance Fx_DangerZone) đạt.

## 9. Đánh giá tiêu chí kết thúc (TestPlan mục 7.2)

- **Ca ưu tiên Cao đã chạy:** tất cả ca đã chạy hoặc ghi rõ lý do "Không test được/Bị chặn" (TC-TUT-02: bot chưa làm tutorial; TC-BUILD-02: không có bản build). → **Đạt có điều kiện**.
- **Lỗi mức Chặn đã báo cáo:** có (BUG-01) kèm cách tái hiện và log. → **Đạt**.
- **Bao phủ yêu cầu:** 43/43 yêu cầu có ≥ 1 ca; yêu cầu bị giới hạn môi trường: R05 (đa chạm), build thật, mạng. → **Đạt trừ giới hạn môi trường**.
- **Tỉ lệ Đạt trung thực:** 70% (76/109); không hạ ngưỡng, thay đổi bộ test được ghi ở cuối `TestCases.md`. → **Đạt**.

## 10. Giới hạn của lần kiểm thử

- Bot đơn giản, chạy ×3 tốc độ ở level 2–10; không đại diện cho người chơi thật (độ khó, cảm giác chơi, thời gian phản xạ).
- Mỗi level chạy độc lập từ save mới (không có nâng cấp tích luỹ, không đi tuần tự); chapter 2, 3 dùng chung 10 bộ stage nên không test riêng.
- Không test: thiết bị cảm ứng thật, build Android/iOS, bản build Windows (build hỏng), Firebase/Facebook thật, mạng yếu/không mạng, đánh giá thị giác tinh (phông chữ lệch, vùng nguy hiểm).
- Nguồn sát thương gán theo "nguồn gần nhất" nên có sai số; `DestroyAlienFar` là vùng collider scene, không phải kẻ gây sát thương.
- Hiệu năng đo trong Editor: trung bình 17,0 ms/frame, tệ nhất 97 ms, 0 frame > 100 ms trong 21 lần chạy — chưa phản ánh điện thoại.

## 11. Khuyến nghị

1. Sửa BUG-01 trước mọi thứ khác (bọc `using UnityEditor...` trong `#if UNITY_EDITOR` hoặc xoá) — không build được thì không có bản chơi thử.
2. Gán clip cho 5 mục nhạc (BUG-02) hoặc xác nhận nhạc được tải theo cách khác.
3. Sửa Pause→Continue (BUG-03), thưởng khi thua (BUG-04), `ApplySeparation` (BUG-05), Next không ổn định (BUG-08), reset nhiệm vụ ngày (BUG-07).
4. Cho người chơi thật chơi level 1, 5 và 10, nhất là level 10 (Solar Eater) và phút đầu (Chaser + hao máu vệ tinh); cân nhắc giảm hao máu vệ tinh hoặc làm nổi bật nút Consume.
5. Xác nhận ý định của nút Thành tựu ẩn (BUG-06), dọn `Consume2.png.meta` (BUG-10), xem bằng mắt BUG-12/13.

## 12. Tệp liên quan

- Tài liệu: `Reports/ClientTest/{Brief,TestPlan,Requirements,TestCases,Traceability}.md`, `TestCases.csv`.
- Kết quả thô: `Reports/ClientTest/results/` (từng ca, từng lần chạy bot `play_Lnn_aK.json`, kịch bản boss `boss_Lnn.json`, `results.json`); lịch sử `Reports/ClientTest/history/`.
- Ảnh chụp: `Reports/ClientTest/<mã-ca>/` (ví dụ `PLAY-L10-a1/L10_a1_boss_fight.png`, `BOSS-L01/`). Log: `Reports/ClientTest/logs/`.
- Mã nguồn test (đã gỡ khỏi `Assets`): `Reports/ClientTest/source/`. Công cụ sinh tài liệu: `Reports/ClientTest/tools/`.

## 13. Dọn dẹp sau kiểm thử

- Unity tự ghi lại các tệp ngoài phạm vi (31 `.meta` Facebook SDK, whirlyblendmodes ×3, Boss_*_Atlas/Material ×6, `google-services-desktop.json.meta`, `LiberationSans SDF - Fallback.asset`, `TheWorld.prefab`, `ProjectSettings.asset`, `UnityConnectSettings.asset`, xoá `Thumbs.db.meta`). `git diff --stat` cho thấy phần lớn là đổi ký tự xuống dòng (LF/CRLF) do Unity ghi lại, không phải thay đổi nội dung có chủ đích; **tất cả đã được hoàn nguyên và không đưa vào commit**. Không có thay đổi `TheWorld.prefab`/`ProjectSettings` nào không giải thích được được giữ lại.
- Bộ test tạm (`Assets/Tests`, `InitTestScene*`) đã xoá; bản sao ở `Reports/ClientTest/source/`. `git status` sạch ở Assets/ProjectSettings/Packages.
- Save người dùng (`data.ss`) đã khôi phục từ bản sao lưu (so sánh byte khớp); `TestResults.xml` do bộ test sinh ra đã xoá; khoá registry không tồn tại.

## 14. Hồi quy sau 210de235

Nhánh test đã merge `claude/workspace` (gồm `ba305afa`: bỏ `using UnityEditor.U2D.Aseprite` và dấu xung đột Consume2.png.meta; `210de235`: ObjectPool bỏ qua Character đã Destroy, SpawnFromPool không để 3 instance thừa active, Player giảm 1% tốc độ mỗi vệ tinh). Chạy lại ngày 2026-12-05 bằng cùng bộ test và bot v2: (a) 3 kịch bản boss tách riêng **có can thiệp trạng thái** (L1/L5/L10) và (b) chơi tự nhiên tới boss, mỗi level 1 lần (lần 5; L1 tốc độ gốc, L5 và L10 ×3), boss ra qua `NextStage` thật sau khi đã có địch bị Destroy. Dữ liệu: `Reports/ClientTest/results/regression_210de235/`, log lọc: `logs/regression_210de235/`, kết quả cũ giữ ở `history/before_210de235/` (ảnh `BOSS-L*` trong thư mục ca là ảnh mới; ảnh cũ nằm trong commit 165044dc).

### 14.1 Kết quả từng lần (sau 210de235)

| Lần chạy | Boss xuất hiện | Cutscene (zoom) | HandleBossStage (cảnh báo / arena / DoAbility) | MissingReferenceException (tổng) | trong `ObjectPool.*` | trong `BaseEnemy.ApplySeparation` (BUG-05) | Kết quả |
|---|---|---|---|---:|---:|---:|---|
| Kịch bản boss L1 | có (MiniBoss_1) | có (22) | có / có / 13 lần | 0 | 0 | 0 | Thắng, trụ 118,0 s, boss thấp nhất 1,4% HP, nổi giận lúc 55,6 s |
| Kịch bản boss L5 | có (MiniBoss_2) | có (22) | có / có / 4 lần | 0 | 0 | 0 | Thua sau 49,6 s, boss còn 73,2% |
| Kịch bản boss L10 | có (SolarEaterBoss) | có (22) | có / không (chết sau 11,4 s) / 0 | 0 | 0 | 0 | Thua sau 11,4 s, boss còn 97,7% |
| Tự nhiên L1 (tốc độ gốc) | có, ở 180,0 s | có (22) | có / có / 0 | 1 | 0 | 1 | Thắng (đánh boss 13,8 s) |
| Tự nhiên L5 (×3) | có, ở 180,1 s | có (22) | có / có / 8 lần | 4 | 0 | 4 | Thắng (đánh boss 60,6 s) |
| Tự nhiên L10 (×3) | có, ở 150,2 s | có (22) | có / có / 10 lần, laser 328 lần quét | 7 | 0 | 7 | Thua (HP thấp nhất 0,6%, boss không bị hạ) |

Cách đếm: từ log Editor của từng lần chạy (`r5_*.log`), đếm khung stack `ObjectPool.DisableAllExcept/EnableAll/SpawnFromPool` trong exception (0 ở cả 6 lần) và khung `BaseEnemy.ApplySeparation` (1/4/7 ở 3 lần chơi tự nhiên; 0 ở 3 kịch bản boss). Mọi MissingReferenceException còn lại đều là `EnemyShooter` đã huỷ, cùng stack `TryGetSeparationBody (BaseEnemy.cs:198)` ← `ApplySeparation (BaseEnemy.cs:144)`. Không có exception nào khác, không có lỗi biên dịch.

### 14.2 So sánh với lần trước (trước 210de235)

| Chỉ tiêu | Trước (bot v2, lần 1/2 hoặc kịch bản cũ) | Sau (lần 5 / kịch bản mới) | Nhận xét |
|---|---|---|---|
| Exception trong `ObjectPool` / `StageSystem.SpawnUnit` khi boss ra | 0 ở 24 lần chạy v2 (và 0 trong 3 kịch bản boss) | 0 ở 6 lần | **Không tái hiện được lỗi `ObjectPool.cs:161` ở bản trước, nên chưa thể xác nhận bằng test này rằng 210de235 đã sửa nó**; chỉ xác nhận không còn xuất hiện (và không có hồi quy). |
| Boss xuất hiện / cutscene / arena | boss luôn ra (REG-A đạt); cutscene zoom 22; arena thường có | giống hệt (arena không tạo ở kịch bản L10 vì chết sau ~11 s, như lần trước) | Không đổi. |
| Thời điểm boss | 180,0–180,3 s (L1–9), 150,2/150,3 s (L10) | 180,0 / 180,1 / 150,2 s | Không đổi. |
| `ApplySeparation` (BUG-05) | L1 lần 2: 2; L5: 4 và 2; L10: 10 và 3 | L1: 1; L5: 4; L10: 7 | **BUG-05 vẫn còn**, đúng dự kiến vì 210de235 không đụng `BaseEnemy`. Số lượng nằm trong khoảng cũ. |
| Kết quả chơi tự nhiên | L1: thua rồi thắng; L5: thắng 2/2; L10: thua 2/2 | L1 thắng; L5 thắng; L10 thua | Không đổi về xu hướng (mỗi mốc chỉ 1 lần, không đủ để so thống kê). |
| Kịch bản boss | L1 thắng (trụ 104,6 s); L5 thua (40,3 s, boss 74,7%); L10 thua (12,4 s, boss 97,8%) | L1 thắng (118,0 s); L5 thua (49,6 s, boss 73,2%); L10 thua (11,4 s, boss 97,7%) | Tương đương; chênh lệch nằm trong dao động giữa các lần chạy. Không đổi kỳ vọng nào. |
| Số vệ tinh tối đa / frame trung bình | 2 / 16,7–17,3 ms | 2 / 16,7–17,5 ms | Không đổi. |

### 14.3 Về các thay đổi của 210de235

- **Không còn thừa địch active sau khi boss ra:** ở cả 3 lần chơi tự nhiên, số địch còn sống ghi mỗi 10 s ngay sau khi boss ra chỉ còn `Boss=1` (L1 giây 190; L5 giây 190; L10 giây 160) — không thấy 3 instance thừa nào bị bật. Đây là đo gián tiếp (chỉ đếm theo loại địch, mỗi 10 s), không kiểm tra từng instance trong pool.
- **Chưa kiểm được "Player giảm 1% tốc độ mỗi vệ tinh":** bộ test không đo tốc độ người chơi nên không có số liệu về thay đổi này; vệ tinh tối đa vẫn là 2 và bot vẫn thắng/thua ở các mốc như cũ. Nếu cần xác nhận thì phải thêm một ca đo vận tốc.
- **Không phát hiện lỗi mới do 210de235:** không có exception mới, số lượng địch theo loại và nhịp sinh địch (L5/L10: Shooter, Chaser, Deployer tăng dần) giống lần trước, thời điểm boss không đổi.
- BUG-01 (`using UnityEditor.U2D.Aseprite`) và BUG-10 (dấu xung đột `Consume2.png.meta`) đã được `ba305afa` xử lý trong mã; project mở và biên dịch bình thường ở lần chạy này (mọi lần chạy PlayMode vào được). **Chưa chạy lại build player** (TC-BUILD-01/02) và chưa chạy lại TC-REG-F trong lần này, nên hai ca đó vẫn giữ kết quả cũ trong `TestCases.md` cho tới khi chạy lại.

### 14.4 Lỗi của bộ test so với lỗi game

Không có thay đổi nào ở bộ test trong lần này (cùng mã nguồn trong `source/`, cùng bot v2); không có lỗi của bộ test phát sinh. Toàn bộ phát hiện mới ở mục này đều là hiện trạng của game (BUG-05 còn nguyên).

### 14.5 Dọn dẹp lần này

Các tệp Unity tự sửa đã hoàn nguyên, bộ test tạm đã xoá khỏi `Assets`, save khôi phục về bản sao lưu gốc (SHA256 `cb07be7d…`); chỉ commit `Reports/`.

## 15. Kiểm tra sau 6 bản sửa (6a51caed → fe115e94) và `ba305afa`

Merge `claude/workspace` vào nhánh test (cafc8a93), chạy lại các ca liên quan và 3 lần chơi tự nhiên (bot v2, ×3: L2, L5, L10, lần 6), cùng ca TC-REG-F, build Windows và chạy bản build 125 s. Kỳ vọng không đổi; bộ test không đổi. Dữ liệu: `results/regression_fixes/`, `logs/regression_fixes/`, `logs/player_2min.log`, `logs/build_windows_after_ba305afa.log`.

| Lỗi | Ca chạy lại | Trước | Sau | Bằng chứng |
|---|---|---|---|---|
| BUG-01 (Chặn) | TC-BUILD-01, TC-BUILD-02 | Không đạt / Bị chặn | **Đạt / Đạt** | Build Windows64 "Result: Success"; ClientTest.exe chạy 125 s, log 1,7 KB không Exception/Error |
| BUG-10 | TC-REG-F | Không đạt | **Đạt** | 0 `.meta` còn dấu xung đột, 0 TMP thiếu font, Fx_DangerZone có 1 instance |
| BUG-05 | 3 lần chơi tự nhiên (L2, L5, L10) | 1–13 exception/lần | **0 / 0 / 0** (không còn khung `ApplySeparation`, không có MissingReferenceException nào) | `logs/regression_fixes/play_*_6.log` |
| BUG-09 | TC-SET-04 | Không đạt | **Đạt** | LanguageCount 0 và 3: 0 exception, panel mở |
| BUG-04 | TC-COMB-15 (TC-COMB-14 giữ Đạt) | Không đạt | **Đạt** | mass 20: cộng 1, hiển thị 1; mass 100: cộng 5, hiển thị 5 |
| BUG-07 | TC-QUEST-05 | Không đạt | **Đạt** | sang ngày mới: tiến độ 0, cờ đã nhận được xoá |
| BUG-03 | TC-STATE-03, TC-PAUSE-01, TC-PAUSE-03 | Không đạt | **Đạt** | 5 vòng Pause/Continue: state InGame; sau Continue timeScale = 1,2 (tốc độ riêng của game, khớp lưu ý của phiên sửa) |
| BUG-08 | TC-STATE-09 | Đạt 1/3 lần chạy trước | **Đạt** 1 lần | Một lần đạt không chứng minh hết lỗi ngẫu nhiên; phiên sửa tự kiểm 6 lần nạp lại scene đều vào level 2 |

Các ca không thay đổi trạng thái: TC-COMB-01, TC-PAUSE-02 (boss vẫn ra ở 180,3 s sau 2 lần Pause), TC-STATE-01/02/05, TC-QUEST-02/03, TC-SET-01. Ba lần chơi tự nhiên: L2 thắng (boss 180,3 s), L5 thắng (180,1 s), L10 thua (150,3 s, như cũ); số liệu chơi không bị ảnh hưởng bởi lần sửa.

**Giới hạn:** (1) TC-PLAY-Lxx và TC-REG-A giữ kết quả của hai lần chạy chính thức trước khi sửa nên vẫn "Không đạt" do exception BUG-05; chưa chạy lại đủ 20 lần, chỉ 3 lần lần 6 (đều 0 exception). (2) BUG-08 gặp ngẫu nhiên, chỉ 1 lần chạy lại. (3) Thay đổi hành vi sau BUG-03: logic chỉ chạy khi state = InGame (LogicSpawnAlien, AddSatellites, TutorialLogic) nay hoạt động lại sau Pause; trong 3 lần chơi và TC-PAUSE-02 không thấy bất thường (boss vẫn ra đúng giờ), nhưng chưa có ca đo riêng.

**Còn tồn đọng:** BUG-02 (nhạc), BUG-06 (nút Thành tựu ẩn), BUG-11 (`FX_bullet_Boss` material), BUG-12 (font), BUG-13 (Fx_DangerZone) — chưa sửa, đang chờ chủ dự án.
