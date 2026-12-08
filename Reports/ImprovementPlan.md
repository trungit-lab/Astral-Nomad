# Phương án cải thiện: boss, nhịp game, chỉ số, chapter

Ngày lập: 2026-12-05, trên nhánh `claude/workspace` (tách từ `main` ở `8b1eb07b`).
Nguồn:
- Đọc code và data trong dự án.
- Đối chiếu các thread Codex: "Kiểm tra tiến độ đồ án tốt nghiệp", "Locate gameplay code", "Plan and add audio system".

Chưa chạy game. Các con số dưới đây được tính từ data, chưa đo trong lúc chơi.

## 1. Vấn đề và nguyên nhân

### 1.1 Không đánh tới được boss
Theo data, boss **phải** xuất hiện:

| Màn (level trong chapter) | Stage data | Boss xuất hiện lúc |
|---|---|---|
| Level 1 | `DataStage-1` | 210 s (3:30) |
| Level 2–4 | `DataStage-2..4` | 300 s (5:00) |
| Level 5–10 | `DataStage-5` | 300 s (5:00) |

Điều kiện chuyển phase chỉ là thời gian (`StageSystem.IsWinCurrentStage`); 5 phase trước boss không có điều kiện thắng nào. Vì vậy nếu đã chơi hơn 5 phút mà vẫn không thấy boss, nhiều khả năng là lỗi khi chạy, không phải do data. Các nghi vấn, xếp theo khả năng:

1. **`StageSystem.SpawnUnit` không kiểm tra null.** `ObjectPool.SpawnFromPool` trả về `null` khi pool của Boss chưa được tạo, hoặc khi `CharacterInfos[Boss]` chưa có prefab. Lúc đó `c.Init(...)` ném NullReferenceException bên trong coroutine. Coroutine chết, boss không ra, game cứ chạy tiếp mà không báo gì trên màn hình.
2. **Đồng hồ dừng:** `gameTimer` chỉ tăng khi `isGameRunning` là true. Thread Codex còn để ngỏ lỗi "nút Continue để game kẹt ở trạng thái Pause". Nếu `Time.timeScale` hoặc trạng thái game bị kẹt thì phase không chuyển.
3. **Boss data đặt sai thời điểm:** `ObjectPool.InitializePools` tạo pool boss bằng `CharacterInfos[Boss]` ngay lúc `StartGame`. Nếu `SetBossData` (trong `LevelItem`/`OpenPanel`/`GameManager`) chạy sau đó thì pool vẫn giữ prefab cũ hoặc rỗng.

Cần chạy thử bằng Unity để biết đúng nguyên nhân nào (xem mục 3, bước A).

### 1.2 Nhịp game chậm, chỉ số đánh tệ
- **Sát thương người chơi không tăng theo cấp.** Cả 5 cấp Star đều có `bulletDamage 10`, `bulletRate 1` (10 DPS), trong khi máu tăng 50 lần (100 → 5000). Người chơi lớn lên nhưng bắn không mạnh hơn.
- **Đánh boss bằng đạn mất rất lâu:** MiniBoss 1000 HP mất khoảng 100 s. Boss cuối 2000 HP (Solar Eater, Rogue Pulsar, Void Leviathan) mất khoảng 200 s. Tính thêm va chạm thì nhanh hơn, nhưng khó kiểm soát.
- **Ngưỡng khối lượng nhảy vọt:** 0 → 250 → 750 → 1500 → **5000**. Từ cấp 4 lên cấp 5 phải tăng thêm 3,3 lần.
- **Shooter dùng chung chỉ số với Chaser.** `NewEnemy/EnemyShooter.asset` trỏ tới stat `EnemyChar`, nên `bulletDamage 0` và HP 100 giống hệt Chaser. Stat riêng `Enemy/EnemyShooter.asset` (HP 200, đạn 5 × 3/s) không được dùng. Cần xác nhận đây có phải ý đồ không.
- **Boss mặc định DeathStar chỉ 200 HP,** quá yếu so với MiniBoss 1000 HP.
- **Boss không bao giờ vào pha "nổi giận".** `BaseBoss.cs:140` so `rb.mass` với 50% `baseHp`, nhưng `Character.cs` gán `rb.mass = stats.baseHp` và giữ cố định, nên điều kiện này không bao giờ đúng. Codex đã phát hiện lỗi này nhưng chưa sửa.
- **`damageMultiplier` trong mỗi phase và `TimePlay 600` có trong data nhưng code không dùng,** nên không có cách tăng độ khó theo thời gian.

### 1.3 Chapter chưa đủ data
- `ChapterDataConfig` khai báo 3 chapter × 10 level. `StageManager.prefab` chỉ có `listMaps = DataStage-1..5`.
- `StageSystem.GetTutorialStageIndex` gom level 5–10 về cùng `DataStage-5`, và bỏ qua chapter (`selectedMapIndex`). Cả 3 chapter vì vậy chơi chung 5 bộ stage.
- **Riêng chapter 1 (galaxy-1, boss cuối Solar Eater):**
  - Level 1–4 dùng MiniBoss 1, level 5–9 dùng MiniBoss 2, level 10 dùng Solar Eater.
  - Còn thiếu 5 bộ stage cho level 6–10. Level 10 cũng chưa có bộ stage riêng cho trận boss cuối.

## 2. Mục tiêu đề xuất cho 1 chapter

| Chỉ tiêu | Hiện tại | Đề xuất |
|---|---|---|
| Thời gian tới boss | 210–300 s | 150–180 s (Codex đã đề xuất 3:00) |
| Thời gian đánh MiniBoss | khoảng 100 s | 40–60 s |
| Thời gian đánh boss cuối | khoảng 200 s | 60–90 s |
| Số bộ stage cho chapter 1 | 5 (level 5–10 dùng chung) | 10, mỗi level một bộ |

## 3. Các bước, xếp từ ít rủi ro đến nhiều rủi ro

Mỗi bước là một commit riêng. Bước nào lỗi thì chỉ cần revert bước đó.

**A. Kiểm tra boss bằng Unity CLI (không đổi gameplay)**
- Thêm một PlayMode test tạm thời:
  - Mở `Main.unity`, bỏ qua tutorial, chọn chapter 1 level 1, rồi gọi `StartGame`.
  - Chạy với `Time.timeScale = 10`.
  - Ghi log mỗi lần đổi phase, mỗi lần sinh boss và mọi exception.
  - Đạt khi boss xuất hiện trước 320 s thời gian game.
- Chạy cho level 1 và level 5.
- Theo yêu cầu cũ của bạn, test tạm sẽ bị xoá sau khi dùng xong.

**B. Sửa chặn lỗi boss (code nhỏ)**
- `StageSystem.SpawnUnit`: nếu `SpawnFromPool` trả về `null` thì ghi `Logs.Error` kèm loại và tên boss, rồi thử tạo lại pool cho Boss. Không để coroutine chết im lặng.
- Sửa thêm nguyên nhân thật mà bước A tìm ra.

**C. Rút ngắn nhịp tới boss (chỉ sửa data)**
- `DataStage-1..5`: đổi `timeToTrigger` thành 0 / 30 / 60 / 100 / 140 / **180**.

**D. Cân bằng chỉ số (chỉ sửa data, trừ một dòng code)**
- **Sát thương người chơi theo cấp:**
  - `bulletDamage`: 10 / 14 / 20 / 28 / 40.
  - `bulletRate`: 1 / 0,909 / 0,8 / 0,714 / 0,625. Trong code, `bulletRate` là **khoảng nghỉ (giây) giữa hai phát bắn** (`Tower.cs`: `WaitForSeconds(fireRate)`; `ShootTarget.cs`: `bulletFireInterval`), không phải số phát mỗi giây. Vì vậy ghi nghịch đảo của 1 / 1,1 / 1,25 / 1,4 / 1,6 phát/giây. Chỉ áp cho 5 cấp của Star; không đổi `bulletRate` của boss và enemy.
  - DPS tăng từ 10 lên 64.
  - Các file chỉ số nằm ở `Assets/Data/CharStats/StarData/*` và `Assets/Data/CharStats/Bosses/*` (các asset trong `Assets/Data/Character/**` chỉ trỏ tới chúng).
- **Ngưỡng khối lượng:** 0 / 250 / 750 / 1500 / **3000** (thay cho 5000).
- **HP boss:**
  - MiniBoss 1, 2, 3: 600 / 800 / 1000.
  - Boss cuối: 1500.
  - DeathStar (mặc định): 600.
- **Shooter:** trỏ `NewEnemy/EnemyShooter` sang một stat riêng, ví dụ chép từ `Enemy/EnemyShooter` nhưng HP 120. Chỉ làm sau khi bạn xác nhận Shooter dùng chung stat với Chaser là ngoài ý muốn.
- **Code, 1 dòng:** `BaseBoss.cs:140` đổi `rb.mass` thành HP hiện tại (`CurrentHp`) để pha nổi giận hoạt động.

**E. Đủ data cho chapter 1 (data, prefab và 1 hàm code)**
- Tạo `DataStage-6..10` bằng cách nhân bản rồi tăng dần độ khó:
  - Mỗi level tăng khoảng 10% `maxNumber` của Chaser/Shooter, cộng thêm 1 Deployer từ level 7.
  - Boss ở 180 s.
  - Level 10 có phase cuối là boss Solar Eater, với các phase trước ngắn hơn (boss ở 150 s).
- Thêm 5 asset vào `listMaps` trong `StageManager.prefab`.
- Thêm cùng 5 asset đó vào khối override `listMaps` của StageManager trong `Assets/Scenes/Main.unity` (size 5 → 10, thêm `data[5..9]`). Scene đang override danh sách này, nên chỉ sửa prefab là chưa đủ.
- Sửa `GetTutorialStageIndex` cho level *n* dùng `listMaps[n]`. Nếu thiếu thì dùng bộ cuối cùng, để không vỡ khi chưa có data.
- Chapter 2 và 3 vẫn dùng chung bộ của chapter 1. Đây là giới hạn đã biết, ghi lại để làm sau.

**F. Sửa các lỗi art có thể hiện ra**
- Sửa 2 file `.meta` còn xung đột merge.
- Gán lại font TMP.
- Xử lý ô trắng `Image1` trong bảng Level Up.

Chi tiết các mục này nằm trong `Reports/MissingArt_Report.md`.

Kết quả khi làm (2026-12-06):
- 2 file `.meta`: bỏ dấu xung đột và **giữ GUID đứng đầu** (`9b51973e…` cho `Fx_DangerZone.prefab`, `7b7b93fd…` cho `Consume2.png`). Đây là GUID Unity đang thực sự dùng (log import: "Attempting to extract it via string matching"), và `Main.unity` đã lưu instance `Fx_DangerZone` theo `9b51973e…` (33 tham chiếu). Đổi sang `41d5c355…` như báo cáo art gợi ý sẽ làm mất instance đó, nên không làm.
- Font TMP: 32 chữ trong `Main.unity` và 5 chữ trong `Prefabs/UI/ListButtons.prefab` trỏ font thiếu `d1e55c77…` được gán sang `bahnschrift-Condensed SDF` (font và material mặc định của nó), là font tuỳ biến đang dùng sẵn trong scene.
- `Image1` trong `UI_LevelUp_*`: GameObject đang tắt (`m_IsActive: 0`) ở cả 4 prefab, không script hay animation nào bật lên, nên không hiện ô trắng. Không sửa.

## 4. Ngoài phạm vi trước hạn Chủ nhật
- Dùng `damageMultiplier` để tăng độ khó theo phase. Việc này phải sửa công thức sát thương, rủi ro cao.
- Stage riêng cho chapter 2 và 3.
- Hành vi Chaser kiểu "lao → nảy → vòng cung", và lực né khi hai enemy lao thẳng vào nhau. Bạn đã nói "đừng làm vội".
- Vẽ art riêng cho DeathStar và các MiniBoss.

## 5. Kiểm chứng
- Sau mỗi bước: Unity CLI biên dịch, chạy EditMode test, chạy PlayMode test boss của bước A.
- Sau bước E: chạy PlayMode test cho level 1, 5 và 10.
- Một phiên kiểm tra riêng, dùng model nhẹ hơn, đối chiếu diff với checklist trong `Reports/VerifySession_Checklist.md`.
