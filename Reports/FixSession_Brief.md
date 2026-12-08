# Brief cho phiên sửa (model Fable 5)

Bạn sẽ sửa một game Unity 6 gần hoàn chỉnh. Đây là đồ án tốt nghiệp, phải xong trước Chủ nhật. **Ưu tiên số một là không phát sinh lỗi mới.** Phương án chi tiết và lý do nằm trong `Reports/ImprovementPlan.md`; đọc file đó trước khi làm.

## Bối cảnh
- Thư mục làm việc: `D:\Unity\UIOracleIsolation\2026-10-10-A01-claude`. Đây là git worktree trên nhánh `claude/workspace`. Bản gốc `D:\Unity\UIOracleIsolation\2026-10-10-A01` (nhánh `main`) thì **không được đụng vào**.
- Unity Editor: `D:\Unity\Unity editor\Installs location\6000.3.9f1\Editor\Unity.exe` (đúng bản 6000.3.9f1 của dự án).
- Game: game không gian 2D cho mobile. Người chơi là một ngôi sao (`CharacterType.Star`), đánh Chaser, Shooter, Deployer, rồi đánh boss ở phase cuối của mỗi stage.
- Các file chính:
  - `Assets/Script/Bot_SpaceShip/New/StageSystem.cs`: chuyển phase, sinh quái và boss.
  - `Assets/Script/Bot_SpaceShip/New/ObjectPool.cs`: pool đối tượng.
  - `Assets/Script/Boss/BaseBoss.cs`: logic boss.
  - `Assets/Data/Stage/DataStage-*.asset`: data các stage.
  - `Assets/Data/Character/**`: chỉ số nhân vật.
  - `Assets/Prefabs/System/StageManager.prefab`: chứa `listMaps`.
  - `Assets/Data/Chapter/ChapterDataConfig.asset`: cấu hình chapter.

## Quy tắc bắt buộc
1. Làm đúng thứ tự A → F trong `ImprovementPlan.md`, mục 3. **Mỗi bước một commit**, message bằng tiếng Anh và nói rõ bước nào. Không gộp nhiều bước vào một commit.
2. Mỗi bước sau khi sửa phải:
   - Biên dịch bằng Unity CLI, không được có lỗi mới.
   - Chạy EditMode test.
   - Từ bước B trở đi, chạy thêm PlayMode test boss.

   Nếu lỗi thì sửa ngay trong bước đó, hoặc revert bước đó rồi báo lại. Không chuyển sang bước sau khi bước trước còn lỗi.
3. **Ưu tiên sửa data hơn sửa code.** Code chỉ được sửa đúng các chỗ ghi trong plan:
   - `StageSystem.SpawnUnit` (kiểm tra null).
   - `StageSystem.GetTutorialStageIndex` (ánh xạ level sang stage).
   - `BaseBoss.cs:140` (`rb.mass` → `CurrentHp`).
   - Nguyên nhân thật mà bước A tìm ra.

   Không refactor, không đổi tên, không dọn code ngoài phạm vi.
4. Sửa file `.asset`, `.prefab`, `.meta` dạng YAML phải **giữ nguyên GUID và fileID**. Tạo asset mới bằng cách sao chép file rồi tạo `.meta` với GUID mới, hoặc chạy script Editor trong batchmode. Không sửa tay GUID của asset đang có.
5. Không merge vào `main`, không push, không xoá file của người dùng. Test tạm ở bước A phải xoá trước commit cuối, vì người dùng yêu cầu như vậy. Mọi file chỉ dùng để chẩn đoán đều phải nằm ngoài `Assets`, hoặc xoá trước khi commit.
6. Bước D, mục Shooter (đổi stat của `NewEnemy/EnemyShooter`): **chỉ làm khi người dùng đã xác nhận**. Nếu chưa có xác nhận thì bỏ qua và ghi vào báo cáo.
7. Nếu bước A cho thấy boss vẫn xuất hiện bình thường, thì nguyên nhân nằm ở cách chơi, ví dụ người chơi chết trước, hoặc kẹt Pause. Khi đó ghi rõ vào báo cáo và vẫn làm bước C (rút ngắn thời gian tới boss).

## Lệnh Unity CLI
Lần mở đầu tiên của worktree phải import toàn bộ asset, mất khá lâu. Hãy chạy nền và chờ. Trước khi chạy, phải đóng mọi Unity Editor đang mở **thư mục này**. Editor mở dự án gốc thì không ảnh hưởng.

```powershell
$u = "D:\Unity\Unity editor\Installs location\6000.3.9f1\Editor\Unity.exe"
$p = "D:\Unity\UIOracleIsolation\2026-10-10-A01-claude"
# Biên dịch và import
& $u -batchmode -nographics -quit -projectPath $p -logFile "$p\Reports\Logs\compile.log"
# EditMode test
& $u -batchmode -nographics -projectPath $p -runTests -testPlatform EditMode -testResults "$p\Reports\Logs\editmode.xml" -logFile "$p\Reports\Logs\editmode.log"
# PlayMode test
& $u -batchmode -projectPath $p -runTests -testPlatform PlayMode -testResults "$p\Reports\Logs\playmode.xml" -logFile "$p\Reports\Logs\playmode.log"
```

Thư mục `Reports/Logs` bị `.gitignore` bỏ qua, nên không commit log. Đọc log, tìm `error CS`, `Exception` và `Compilation failed`.

**Lưu ý về `Packages/manifest.json`:** file này trỏ tới `file:D:/Unity/UIOracleIsolation/2026-10-10-A01/OfflinePackages/...`, tức thư mục của dự án gốc. Cứ để nguyên, đừng sửa: worktree vẫn đọc được các package đó.

## Kết quả cần giao
- Các commit A → F trên `claude/workspace`, mỗi commit đã biên dịch và test đạt.
- `Reports/FixSession_Result.md`, gồm:
  - Từng bước đã làm gì.
  - Các con số đã đổi (trước → sau).
  - Kết quả test, kèm thời điểm boss xuất hiện đo được ở level 1, 5 và 10.
  - Những gì đã bỏ qua và lý do.
  - Những rủi ro còn lại.
