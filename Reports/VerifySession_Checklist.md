# Checklist cho phiên kiểm tra (model nhẹ hơn)

Phiên này **chỉ kiểm tra, không sửa**. Nếu phát hiện vấn đề, ghi vào `Reports/VerifySession_Result.md` và để người dùng quyết định.

Thư mục: `D:\Unity\UIOracleIsolation\2026-10-10-A01-claude`, nhánh `claude/workspace`. Phương án nằm ở `Reports/ImprovementPlan.md`, báo cáo của phiên sửa nằm ở `Reports/FixSession_Result.md`. Các lệnh Unity CLI có trong `Reports/FixSession_Brief.md`.

## 1. Phạm vi thay đổi
- [ ] Chạy `git log --oneline 8b1eb07b..HEAD`: các bước A–F mỗi bước một commit, message rõ ràng.
- [ ] Chạy `git diff --stat 8b1eb07b..HEAD`: chỉ được thay đổi các file sau.
  - `Assets/Data/Stage/*`
  - `Assets/Data/CharStats/**` (chỉ số Star và boss thực tế nằm ở đây; `Assets/Data/Character/**` chỉ trỏ tới chúng và không cần đổi)
  - `Assets/Prefabs/System/StageManager.prefab`
  - `Assets/Scenes/Main.unity`: chỉ khối override `listMaps` của StageManager (size 5 → 10 và 5 dòng `data[5..9]`). Scene đang override danh sách này, nên chỉ sửa prefab thì game vẫn chỉ thấy 5 bộ stage.
  - `StageSystem.cs`, `BaseBoss.cs`
  - Các file của mục F: `Fx_DangerZone.prefab.meta` và `Consume2.png.meta` (chỉ bỏ dấu xung đột, giữ GUID đứng đầu `9b51973e…` và `7b7b93fd…` mà Unity đang dùng); `Assets/Scenes/Main.unity` và `Assets/Prefabs/UI/ListButtons.prefab` (chỉ các cặp dòng `m_fontAsset` / `m_sharedMaterial` chuyển từ font thiếu `d1e55c77…` sang `bahnschrift-Condensed SDF` `825d7ec4…`)
  - `Reports/*`

  Có file ngoài danh sách này thì ghi lại.
- [ ] Không còn file test tạm nào trong `Assets` (ví dụ `Assets/Tests/BossSpawn*`).
- [ ] Không có file `.meta` nào bị đổi GUID của asset cũ. Kiểm tra bằng `git diff 8b1eb07b..HEAD -- '*.meta'`: chỉ được có `.meta` mới, hoặc 2 file sửa xung đột merge.
- [ ] Nhánh `main` vẫn ở `8b1eb07b`.

## 2. Biên dịch và test
- [ ] Unity CLI biên dịch không có `error CS`.
- [ ] EditMode test đạt hết.
- [ ] Nếu phiên sửa còn để lại PlayMode test boss, hoặc bạn tạo lại nó trong thư mục tạm: chạy level 1, 5 và 10. Boss phải xuất hiện trước 200 s thời gian game và không có exception.

## 3. Đối chiếu số liệu với plan
- [ ] `DataStage-1..10`: phase boss có `timeToTrigger` từ 150 đến 180. Các phase trước tăng dần theo thời gian.
- [ ] Chỉ số Star cấp 1–5:
  - `bulletDamage` là 10 / 14 / 20 / 28 / 40.
  - `bulletRate` là 1 / 0,909 / 0,8 / 0,714 / 0,625. Đây là khoảng nghỉ (giây) giữa hai phát bắn, tức nghịch đảo của 1 / 1,1 / 1,25 / 1,4 / 1,6 phát/giây (xem `Tower.cs`, `ShootTarget.cs`). `bulletRate` của boss và enemy không đổi.
  - `massRequired` cấp 5 là 3000.
- [ ] HP boss: MiniBoss 1, 2, 3 là 600 / 800 / 1000. Boss cuối là 1500. DeathStar là 600.
- [ ] `StageManager.prefab` có `listMaps` đủ 10 phần tử, đúng thứ tự `DataStage-1..10`.
- [ ] `GetTutorialStageIndex`: level *n* chọn `listMaps[n]`. Nếu *n* vượt ngoài danh sách thì dùng bộ cuối cùng, không ném lỗi.
- [ ] `BaseBoss.cs`: điều kiện pha nổi giận dùng HP hiện tại, không dùng `rb.mass`.
- [ ] `StageSystem.SpawnUnit`: có kiểm tra null và ghi log lỗi.

## 4. Rủi ro cần soi kỹ
- [ ] Trong mọi `DataStage`, `maxNumber` của Boss vẫn là 1 và `KillBoss > 0` vẫn là điều kiện thắng của phase cuối.
- [ ] Tutorial (`TutorialStage.asset`) không bị đổi.
- [ ] Không có thay đổi ở `Packages/manifest.json`, `ProjectSettings/*`, các plugin SDK (Firebase, Facebook).

## Kết quả
Ghi vào `Reports/VerifySession_Result.md`. Mỗi mục ghi Đạt, Không đạt hoặc Không kiểm tra được, kèm bằng chứng ngắn: lệnh đã chạy, dòng log, hoặc dòng diff.
