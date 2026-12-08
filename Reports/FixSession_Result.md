# Kết quả phiên sửa (bước A → F)

Ngày: 2026-12-05 → 2026-12-06. Nhánh `claude/workspace`, thư mục `D:\Unity\UIOracleIsolation\2026-10-10-A01-claude`. Unity 6000.3.9f1, chạy bằng CLI (batchmode). Không đụng nhánh `main`, không push, không merge.

## Tóm tắt

- Cả 6 bước A–F đã làm xong, mỗi bước một commit. Sau mỗi bước: biên dịch 0 `error CS`, EditMode đạt, PlayMode test boss đạt.
- **Boss không hề bị lỗi sinh ra.** Ở bản gốc chưa sửa, boss vẫn xuất hiện đúng giờ theo data (210 s ở level 1, 300 s ở level 5 và 10). Lý do "chơi lâu không gặp boss" là phải sống đủ 3,5–5 phút, chết thì chơi lại từ đầu. Sau bước C và E, boss xuất hiện ở 180 s (level 1–9) và 150 s (level 10).
- Mục Shooter của bước D **bỏ qua** vì người dùng chưa xác nhận.
- Hai chỗ làm khác plan gốc, đều đã được phiên điều phối duyệt và đã sửa lại plan/checklist cho khớp: `bulletRate` ghi dạng nghịch đảo (bước D), và sửa thêm override `listMaps` trong `Main.unity` (bước E).
- Một chỗ làm khác gợi ý của `MissingArt_Report.md`: file `.meta` của `Fx_DangerZone` giữ GUID `9b51973e…`, không phải `41d5c355…` (bước F, có giải thích).
- Chưa ai nhìn game bằng mắt sau các thay đổi. Mọi kiểm tra đều là test tự động không có màn hình.

## Các commit

| Bước | Commit | Nội dung |
|---|---|---|
| A | `fd47436f` | Thêm PlayMode test tạm đo thời điểm boss xuất hiện |
| B | `3ca20b6c` | `StageSystem.SpawnUnit` kiểm tra null, tạo lại pool boss |
| C | `7bd9aa86` | `DataStage-1..5`: boss ở 180 s |
| D | `9e0c540e` | Chỉ số Star, HP boss, pha nổi giận của boss |
| E | `2ffc7196` | `DataStage-6..10`, `listMaps` 10 phần tử, ánh xạ level → stage |
| F | `9b240598` | 2 file `.meta` xung đột, font TMP thiếu |
| — | commit cuối | Xoá test tạm khỏi `Assets`, thêm báo cáo này |

## Kết quả test

Lệnh chạy đúng như trong `FixSession_Brief.md`. EditMode: dự án không có test EditMode riêng, chỉ có 1 test `RequiredTest` của package, luôn đạt.

PlayMode test boss (`BossSpawnTempTests`): mở `Main.unity`, đánh dấu tutorial đã xong, mở bảng chọn màn chapter 1, bấm nút level như người chơi, chạy `Time.timeScale = 10`, ghi mỗi lần đổi phase, lúc boss xuất hiện và mọi exception. Test giữ máu người chơi luôn đầy để đo đồng hồ của stage chứ không đo khả năng sống sót.

**Thời điểm boss xuất hiện (giây, theo `StageSystem.gameTimer`):**

| Sau bước | Level 1 | Level 5 | Level 10 | Số test đạt | Exception trong luồng chơi |
|---|---|---|---|---|---|
| A (bản gốc) | 210,2 (MiniBoss_1, 1000 HP) | 300,4 (MiniBoss_2, 1000 HP) | 300,9 (Solar Eater, 2000 HP) | 3/3 | 0 |
| B | 210,6 | 300,1 | 301,1 | 4/4 | 0 |
| C | 184,8 | 181,0 | 181,0 | 4/4 | 0 |
| D | 181,0 (600 HP) | 182,0 (800 HP) | 180,6 (1500 HP) | 4/4 | 0 |
| E | 180,8 | 180,7 | 152,0 (`DataStage-10`) | 5/5 | 0 |
| F | 180,1 | 181,5 | 152,3 | 5/5 | 0 |

Sai số vài giây là do test lấy mẫu ở tốc độ 10x. Phase chuyển đúng mốc data (ví dụ level 10 sau bước E: 25,0 / 50,5 / 86,2 / 120,3 / 150,4).

Các test thêm:
- **Bước B, `BossPoolMissing_StillSpawns`:** xoá pool boss trước phase boss. Boss vẫn xuất hiện (181,0 s), log có đúng 1 dòng `SpawnUnit: cannot spawn Boss …`.
- **Bước E, `AllLevels_LoadOwnStage`:** lúc chạy `StageSystem.listMaps.Count == 10`; level 1..10 load đúng `DataStage-1..10`; `timeToTrigger` của phase boss là 180 cho level 1–9 và 150 cho level 10.

## Từng bước: đã làm gì, số trước → sau

### A. Kiểm tra boss (không đổi gameplay)
- Kết luận: boss xuất hiện bình thường ở bản gốc, không có exception trong `StageSystem` / `ObjectPool` / boss. Ba nghi vấn trong plan (pool null, đồng hồ dừng, boss data đặt sai lúc) đều không xảy ra trên đường chơi bình thường: `LevelItem` gọi `SetBossData` trước `StartGame`.
- Theo quy tắc 7 của brief: nguyên nhân nằm ở cách chơi (phải sống tới 210–300 s), nên vẫn làm bước C.
- Bảng Level Up dừng game (`Time.timeScale = 0`) ở khoảng giây 77–82 để chờ chọn buff. Đây là luồng bình thường; test tự cho chạy tiếp.

### B. Chặn lỗi boss (`StageSystem.SpawnUnit`)
- Nếu `SpawnFromPool` trả về `null`: ghi `Logs.Error` kèm loại nhân vật, tên boss data và tên prefab. Với Boss thì gọi `ObjectPool.InitializePools(Boss, 1)` rồi thử lại một lần. Vẫn `null` thì `return`, coroutine sinh quái không chết.
- Không có nguyên nhân thật nào khác để sửa (xem bước A).

### C. Rút ngắn nhịp tới boss (chỉ data)
`timeToTrigger` của 6 phase:

| File | Trước | Sau |
|---|---|---|
| `DataStage-1` | 0 / 30 / 80 / 110 / 180 / 210 | 0 / 30 / 60 / 100 / 140 / 180 |
| `DataStage-2..5` | 0 / 60 / 120 / 180 / 240 / 300 | 0 / 30 / 60 / 100 / 140 / 180 |

Danh sách quái của từng phase giữ nguyên.

### D. Cân bằng chỉ số
Các file chỉ số nằm ở `Assets/Data/CharStats/**` (không phải `Assets/Data/Character/**` như checklist cũ ghi; đã sửa checklist).

**Star (`CharStats/StarData`):**

| Cấp | `bulletDamage` | `bulletRate` (khoảng nghỉ, giây) | DPS | `massRequired` |
|---|---|---|---|---|
| 1 | 10 → 10 | 1 → 1 | 10 → 10 | 0 |
| 2 | 10 → 14 | 1 → 0,909 | 10 → 15,4 | 250 |
| 3 | 10 → 20 | 1 → 0,8 | 10 → 25 | 750 |
| 4 | 10 → 28 | 1 → 0,714 | 10 → 39,2 | 1500 |
| 5 | 10 → 40 | 1 → 0,625 | 10 → 64 | 5000 → 3000 |

**Khác plan gốc:** trong code, `bulletRate` là khoảng nghỉ giữa hai phát bắn (`Tower.cs`: `WaitForSeconds(fireRate)`; `ShootTarget.cs`: `bulletFireInterval`), không phải số phát mỗi giây. Ghi 1 / 1,1 / 1,25 / 1,4 / 1,6 như plan sẽ làm người chơi bắn chậm dần. Vì vậy ghi nghịch đảo để giữ đúng ý đồ DPS 10 → 64. `bulletRate` của boss và enemy không đổi.

**HP boss (`CharStats/Bosses`, trường `baseHp`):**

| Boss | Trước | Sau |
|---|---|---|
| MiniBoss 1 | 1000 | 600 |
| MiniBoss 2 | 1000 | 800 |
| MiniBoss 3 | 1000 | 1000 (giữ nguyên) |
| Solar Eater, Rogue Pulsar, Void Leviathan | 2000 | 1500 |
| DeathStar (boss mặc định) | 200 | 600 |

**Code, 1 dòng (`BaseBoss.cs:140`):** `_character.rb.mass` → `_character.CurrentHp`. Từ giờ khi boss còn dưới 50% máu, thời gian chờ giữa hai chiêu giảm một nửa. Trước đây điều kiện này không bao giờ đúng.

### E. Đủ data cho chapter 1
- Tạo `DataStage-6..10` bằng cách chép `DataStage-5` (sau bước C), GUID mới, `.meta` chép từ `DataStage-5.asset.meta`.
- `maxNumber` theo phase 2–5 (phase 1 và phase boss giống `DataStage-5`):

| Stage | Chaser | Shooter | Deployer (phase 3–5) | Boss lúc |
|---|---|---|---|---|
| 5 (gốc) | 8 / 8 / 9 / 10 | 3 / 4 / 4 / 4 | 1 / 2 / 2 | 180 s |
| 6 | 9 / 9 / 10 / 11 | 3 / 4 / 4 / 4 | 1 / 2 / 2 | 180 s |
| 7 | 10 / 10 / 11 / 12 | 4 / 5 / 5 / 5 | 2 / 3 / 3 | 180 s |
| 8 | 11 / 11 / 12 / 13 | 4 / 5 / 5 / 5 | 2 / 3 / 3 | 180 s |
| 9 | 12 / 12 / 13 / 15 | 4 / 6 / 6 / 6 | 2 / 3 / 3 | 180 s |
| 10 | 13 / 13 / 14 / 16 | 5 / 6 / 6 / 6 | 2 / 3 / 3 | 150 s (0 / 25 / 50 / 85 / 120 / 150) |

  Công thức: `round(giá trị ở stage 5 × 1,1^(level − 5))` cho Chaser và Shooter; Deployer +1 từ level 7. Shooter của stage 6 trùng stage 5 do làm tròn.
- `StageManager.prefab`: `listMaps` có 10 phần tử, đúng thứ tự `DataStage-1..10`.
- **Khác plan gốc:** `Assets/Scenes/Main.unity` đang override `listMaps` của StageManager, nên chỉ sửa prefab thì game vẫn chỉ thấy 5 bộ. Đã sửa đúng khối override đó: `size` 5 → 10 và thêm `data[5..9]` (diff: +21 −1 dòng).
- `StageSystem.GetTutorialStageIndex`: bỏ `switch` gom level 5–10 về stage 5; giờ trả về `Mathf.Clamp(level, 0, listMaps.Count − 1)`. Thiếu data thì dùng bộ cuối, không ném lỗi.
- Phase boss ở cả 10 stage vẫn là Boss `maxNumber 1` với điều kiện thắng `KillBoss > 0`. `TutorialStage.asset` không đổi.

### F. Lỗi art
- **2 file `.meta` còn dấu xung đột merge:** bỏ dấu xung đột, giữ GUID đứng đầu.
  - `Fx_DangerZone.prefab.meta` giữ `9b51973e…`. Báo cáo art gợi ý giữ `41d5c355…`, nhưng Unity đang đọc file này bằng cách dò chuỗi và lấy `9b51973e…`, và `Main.unity` lưu instance `Fx_DangerZone` theo đúng GUID đó (33 tham chiếu, so với 13 override cũ theo `41d5c355…`). Đổi sang `41d5c355…` sẽ làm mất instance trong scene.
  - `Consume2.png.meta` giữ `7b7b93fd…` (GUID Unity đang dùng). Không asset nào tham chiếu GUID nào trong hai cái.
  - Kết quả: hai cảnh báo "GUID cannot be extracted by the YAML Parser" biến mất, không tham chiếu nào đổi.
- **Font TMP thiếu (`d1e55c77…`):** 32 chữ trong `Main.unity` và 5 chữ trong `Prefabs/UI/ListButtons.prefab` được gán sang `bahnschrift-Condensed SDF` (`825d7ec4…`) cùng material mặc định của font đó. Đây là font tuỳ biến mà 10 chữ khác trong scene đang dùng. Diff chỉ gồm các cặp dòng `m_fontAsset` / `m_sharedMaterial`.
- **`Image1` trong `UI_LevelUp_*`:** không sửa. GameObject này đang tắt (`m_IsActive: 0`) ở cả 4 prefab, không script hay animation nào bật nó, nên không có ô trắng.

## Những gì bỏ qua và lý do

| Mục | Lý do |
|---|---|
| Bước D, đổi stat của `NewEnemy/EnemyShooter` | Người dùng chưa xác nhận Shooter dùng chung stat với Chaser là ngoài ý muốn. |
| Bước F, `Image1` | Không hiện ra trong game (xem trên). |
| Bước F, `GameVFX/.../Menu/Button.prefab` (1 chữ dùng font thiếu) | Ngoài phạm vi báo cáo art nêu (Main.unity và ListButtons); chưa xác định prefab này có dùng trong build. |
| Bước F, material laser của Solar Eater, sprite khung Level Up, ảnh người chơi ở menu | Cần làm lại asset, không sửa được bằng cách gán lại; plan không yêu cầu. |

## Test tạm

- Đã xoá `Assets/Tests` (cả `.meta`) trong commit cuối. Sau khi xoá: biên dịch 0 `error CS`, EditMode đạt.
- Bản sao để phiên kiểm tra dùng lại nằm ở `Reports/TempTests/BossSpawnTemp/` (ngoài `Assets`, Unity không biên dịch). Muốn chạy lại: chép thư mục này vào `Assets/Tests/BossSpawnTemp/`, chạy lệnh PlayMode trong brief, rồi xoá đi. Biến môi trường `BOSS_TEST_DEADLINE` đặt hạn boss phải xuất hiện (mặc định 320; tôi dùng 200 từ bước C). Kết quả từng level ghi ra `Reports/Logs/bossprobe_*.txt`.
- Test dùng chung file save và PlayerPrefs của Editor (`AppData/LocalLow/SVPlanetOracleIsolation/CB-A01-20261010/data.ss`, khoá `__CurrentTutorialStep`). Nó sao lưu trước và khôi phục sau mỗi test; sau lần chạy cuối không còn file sao lưu sót lại. Nếu Unity bị tắt ngang giữa lúc test chạy thì phần khôi phục không chạy.

## File Unity tự sửa khi chạy (đã revert, không commit)

Mỗi lần chạy, Unity 6000.3.9f1 tự ghi lại một số file ngoài phạm vi. Sau khi tiến trình Unity thoát hẳn, tôi `git checkout -- <đúng tên file>` từng file trong danh sách dưới; không dùng `git checkout .`, `reset --hard` hay `clean`. Không file `.cs` nào bị Unity sửa, không file nào bị sửa theo cách khác nhau giữa các lần chạy.

- 31 file `.meta` của Facebook SDK: `PluginImporter` nâng `serializedVersion` 2 → 3, GUID giữ nguyên.
  - `Assets/FacebookSDK/Plugins/Android/Facebook.Unity.Android.dll.meta`
  - `Assets/FacebookSDK/Plugins/Canvas/CanvasJSSDKBindings.jslib.meta`, `Facebook.Unity.Canvas.dll.meta`
  - `Assets/FacebookSDK/Plugins/Windows/Facebook.Unity.Windows.dll.meta`, `LibFBGManaged.dll.meta`, `XInputDotNetPure.dll.meta`
  - `Assets/FacebookSDK/Plugins/Windows/x64/`: `LibFBGPlatform`, `LibFBGUI`, `WebView2Loader`, `XInputInterface`, `cpprest_2_10`, `libcrypto-3-x64`, `libcurl`, `libssl-3-x64`, `tinyxml2`, `zlib1` (`.dll.meta`)
  - `Assets/FacebookSDK/Plugins/Windows/x86/`: `LibFBGPlatform`, `LibFBGUI`, `WebView2Loader`, `XInputInterface`, `cpprest_2_10`, `libcrypto-3`, `libcurl`, `libssl-3`, `tinyxml2`, `zlib1` (`.dll.meta`)
  - `Assets/FacebookSDK/Plugins/iOS/Facebook.Unity.IOS.dll.meta`
  - `Assets/FacebookSDK/SDK/Editor/iOS/Swift/`: `FBSDKShareTournamentDialog`, `FBSDKTournament`, `FBSDKTournamentFetcher`, `FBSDKTournamentUpdater` (`.swift.meta`)
- `Assets/StreamingAssets/google-services-desktop.json.meta`: Firebase tạo lại file, GUID đổi `a71ca113…` → `265f675f…`. Không asset nào tham chiếu GUID cũ.
- `Assets/Sprites/Remake/End/Thumbs.db.meta`: Unity xoá vì là meta mồ côi (không có `Thumbs.db`).
- `ProjectSettings/ProjectSettings.asset` (từ lần chạy PlayMode đầu): thêm field mặc định (`androidDisplayOptions`, `AndroidPreferredDataLocation`, `AndroidAllowedArchitectures`, `allowedHttpConnections`), nâng iOS/tvOS 13.0 → 15.0 và macOS 11.0 → 12.0. Không đổi bundle id, version, keystore, scripting backend hay API Android.
- `Assets/Prefabs/Entity/TheWorld.prefab`: chỉ đổi ký tự xuống dòng.
- 9 file Spine (`Assets/Sprites/Bosses/Boss_{RoguePulsar,SolarEater,VoidLeviathan}_{Atlas.asset,Material.mat}` và `Spine Examples/.../whirlyblendmodes_*`) hiện "modified" ngay sau lần import đầu nhưng nội dung không khác (chỉ ký tự xuống dòng); `git diff` rỗng.

## Rủi ro còn lại

1. **Unity tự nâng định dạng khi import.** Các file liệt kê ở mục trên là thay đổi định dạng do Unity 6000.3.9f1 tự làm, không đổi hành vi game. Dự án gốc cũng sẽ bị nâng cấp như vậy khi mở bằng Editor. Khi mở worktree này bằng Editor, `git status` sẽ lại hiện các file đó; đừng commit lẫn vào.
2. **Chưa kiểm tra bằng mắt.** Font mới (`bahnschrift-Condensed`) có thể làm chữ lệch hoặc tràn khung ở 32 chữ trong `Main.unity` và 5 chữ trong `ListButtons`. Cần mở game xem menu, bảng chọn màn, HUD.
3. **Cân bằng chưa đo bằng người chơi thật.** Thời gian đánh boss mới chỉ là tính toán. Trong một lần chạy test (người chơi được giữ đầy máu), MiniBoss 1 600 HP chết sau chưa tới 15 giây chỉ vì va chạm, nên có thể boss đang hơi yếu trước đòn húc. Level 9–10 có tới 15–16 Chaser cùng lúc, chưa ai chơi thử.
4. **Pha nổi giận của boss giờ mới hoạt động lần đầu.** Dưới 50% máu boss ra chiêu nhanh gấp đôi; chưa chơi thử xem có quá khó không.
5. **Bản build điện thoại:** `GameManager.cs` và `LosePanel.cs` có `using UnityEditor.U2D.Aseprite;`. Dòng này biên dịch được trong Editor nhưng sẽ làm hỏng bản build cho máy thật. Có sẵn từ trước, nằm ngoài phạm vi code được sửa, nên chưa đụng.
6. **`Logs.Error` chỉ ghi trong Editor và Development build.** Ở bản Release, miếng chặn của bước B vẫn tạo lại pool boss nhưng không ghi log.
7. **`PlanetaryDefenceSystems.prefab` và `LifeEvoDone.prefab`** tham chiếu GUID `9b51973e…` với ý là `FX_Upgrade_Weapon` (prefab này hiện mang GUID `a2feb6c1…`), nên chúng đang nhận nhầm `Fx_DangerZone`. Có sẵn từ trước và bước F không làm đổi; muốn sửa đúng phải gán lại trong Editor.
8. **Exception có sẵn khi đổi scene:** `ListPlanetUI.Init` (gọi từ `Character.OnDisable`) ném `MissingReferenceException` lúc scene cũ bị huỷ. Xuất hiện cả ở bản gốc, không nằm trong luồng chơi, chưa sửa.
9. **Chapter 2 và 3** vẫn dùng chung 10 bộ stage của chapter 1 (giới hạn đã biết trong plan).
10. **Tốc độ game:** `HUDSystem.Start` đặt 1,2x nhưng `GameManager.ChangeGameState(InGame)` đặt lại 1x. Nhịp thực tế phụ thuộc thứ tự gọi; chưa đụng.
