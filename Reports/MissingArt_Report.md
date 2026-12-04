# Báo cáo art bị thiếu

Ngày quét: 2026-12-05, trên commit `8b1eb07b` (nhánh `main`).
Cách quét: đọc mọi scene, prefab, asset, material và animation của game (bỏ qua các gói asset store và plugin), tìm tham chiếu tới GUID mà không file `.meta` nào trong dự án định nghĩa. Sau đó tra từng GUID trong toàn bộ lịch sử git. Chưa mở dự án bằng Unity để kiểm tra bằng mắt.

Tổng cộng: 46 file có 182 tham chiếu hỏng, trỏ tới 25 asset không còn tồn tại.

## 0. Cái nào thực sự hiện trong game (kiểm tra bổ sung)

Lần theo tham chiếu từ các gốc của bản build: scene `Main.unity`, thư mục `Resources` và Addressables. Kết quả: 30 trên 46 file có nằm trong bản build. Nhưng nằm trong bản build chưa chắc đã hiện ra, vì code gán lại sprite khi chạy:

- **Sprite hành tinh bị xoá: gần như không hiện, đúng như bạn thấy.** `Character.cs:163` gán `spriteRenderer.sprite = stats.sprite` từ data từng cấp. Mọi stage đều bắt đầu với người chơi là `Star` (`startPlayerCharacterType: 5`). Star, Planet và Asteroid lấy ảnh mới trong `Sprites/Remake/Ingame` (`Star1–5`, `Planet1–5`, `Asteroid`). Các loại Asteroid, LifePlanet, GasGiant, NeutronStar, BlackHole đều được đánh dấu "Not In Use" trong enum `CharacterType`. Vì vậy ảnh cũ trong prefab bị ghi đè, xoá đi không gây lỗi.
- **Còn dùng ảnh cũ ở hai chỗ:**
  - Ảnh người chơi ở menu (`SetImagePlayer.playerImages` trong `Main.unity`). Nếu sprite rỗng, code tự ẩn ảnh mà không báo lỗi.
  - Các nút trong `ListButtons.prefab`, nút Cheat, và `GodSpawn` (chỉ dùng khi cheat).
- **Boss DeathStar, MiniBoss 1–3 và cả ba boss Spine:** khi chạy, sprite gốc đều bị thay bằng `Planet5.png` (trường `stats.sprite` của boss). DeathStar và các MiniBoss vì vậy hiện bằng ảnh hành tinh, tức là chưa có art riêng.
- **Những thứ có khả năng hiện ra thật:**
  - Font TMP thiếu: chữ sẽ rơi về LiberationSans.
  - `Image1` trong `UI_LevelUp_*`: đang bật, màu trắng, không có sprite, nên sẽ hiện ô trắng nếu bảng Level Up xuất hiện.
  - Material laser của Solar Eater.
  - `Fx_DangerZone.prefab.meta` còn dấu xung đột merge.

  Cần chạy thử trong Unity để xác nhận từng mục.
- **Không dùng trong build:** Black Hole 2–4, LifeEvoDone, Victory, các prefab `_WorkSpace/.../LevelUp/*_Skill`, toàn bộ `Snek_VFX`, `UISoftMask.asset`, `BuildScriptVirtualMode.asset`.

## 1. Khôi phục được từ commit cũ

Commit `2ea78c2d` ("update", 2026-10-21) đã xoá cả thư mục `Assets/Sprites/Planets`, dù game vẫn đang dùng các ảnh này. Toàn bộ 11 ảnh và file `.meta` (giữ nguyên GUID) vẫn còn trong commit `b339eaa8` (2026-10-13). Chỉ cần khôi phục lại là mọi tham chiếu tự nối lại, không phải gán tay.

| Sprite | Dùng ở đâu |
|---|---|
| `Star.png` | `Prefabs/Planets/Star.prefab`; ảnh tạm của `DeathStarBoss`, `MiniBoss_1`, `MiniBoss_2`, `MiniBoss_3`; ảnh tiến hoá người chơi trong `Main.unity`; `UI/ListButtons.prefab` |
| `Meteoroid.png` | `Planets/Meteoroid.prefab`; ảnh người chơi mặc định (`Player - Image`, `State1 - Image`) trong `Main.unity`; `ListButtons` |
| `Asteroid.png` | ảnh tiến hoá người chơi; `ListButtons` |
| `Planet.png` | ảnh tiến hoá người chơi; `ListButtons` |
| `Life_planet.png` | `Life Planet.prefab`, `LifeEvoDone.prefab`; ảnh tiến hoá người chơi; `ListButtons` |
| `Gas_giant.png` | `Gas Gaint.prefab`; ảnh tiến hoá người chơi; `ListButtons` |
| `Neutron_star.png` | `Neutron Star.prefab`; ảnh tiến hoá người chơi; `ListButtons` |
| `Black_hole.png` | `Black Hole.prefab`; ảnh tiến hoá người chơi; nút Cheat; `ListButtons` |
| `Black_hole2.png` | `Black Hole2.prefab` |
| `Black_hole3.png` | `Black Hole3.prefab` |
| `Black_hole4.png` | `Black Hole4.prefab`; SpriteRenderer gốc của `RoguePulsarBoss`, `SolarEaterBoss`, `VoidLeviathanBoss` |

Đây là chuỗi tiến hoá của chính nhân vật người chơi (`playerImages` trong `Main.unity`), nên đây là lỗi nặng nhất. Các file data trong `Data/Character/Not Use Now` cũng trỏ tới những ảnh này.

Lệnh khôi phục (chưa chạy, cần bạn duyệt):

```powershell
git checkout b339eaa8 -- Assets/Sprites/Planets
```

## 2. File `.meta` còn dấu xung đột merge

Hai file `.meta` vẫn còn nguyên dấu `<<<<<<<<` / `>>>>>>>>` từ một lần merge cũ, có từ commit `b339eaa8`. Unity không đọc được các file này, nên sẽ cấp GUID mới và làm đứt tham chiếu.

| File | Hậu quả |
|---|---|
| `Assets/GameVFX/Cosmic Battle Evolution/Prefabs/Fx/UI/Fx_DangerZone.prefab.meta` | `Main.unity` dùng prefab này (GUID `41d5c355…`) với 12 override. Hiệu ứng cảnh báo vùng nguy hiểm có thể mất. Nên giữ GUID `41d5c355…`. |
| `Assets/Sprites/Remake/Ingame/Consume2.png.meta` | Xung đột giữa GUID `7b7b93fd…` và `8f5ce291…`. Cần kiểm tra GUID nào đang được dùng rồi giữ lại GUID đó. |

## 3. Không có trong lịch sử, cần làm lại hoặc gán lại

| Asset thiếu (GUID) | Dùng ở đâu | Mức độ | Gợi ý |
|---|---|---|---|
| Font TextMesh Pro (`d1e55c77…`) | 32 trên 67 chữ TMP trong `Main.unity`, cộng 5 chữ trong `ListButtons.prefab` | Cao | Chữ sẽ rơi về font mặc định LiberationSans, sai phong cách. Gán lại một font đang có trong `Assets/Font` (Bahnschrift hoặc Fira Sans). |
| Material laser (`e823cd5b…`) | `FX_Laser_Beam` của `SolarEaterBoss` (4 chỗ); `Snek_VFX` `FX_Laser_Hit_Pink`, `FX_Laser_Pink_Muzzle` | Cao | Tia laser của boss Solar Eater sẽ hiện màu hồng hoặc không hiện. Cần làm lại material laser. |
| Sprite khung Level Up (`af893a95…`, `b8013e21…`) | `0_WorkSpace/VFX/Prefabs/UI/UI_LevelUp_*` (Common, Rare, Epic, Legendary) | Trung bình | Commit `56dbcf97` đã xoá `skill_Epic/Rare/Legendary.png` và `iconSkill_box.png`. Cần vẽ lại hoặc gán ảnh khác. |
| Icon nhân vật trong thẻ skill (`3337e4e5…`) cùng 2 shader mask (`8d19bf0a…`, `9734f204…`) | `_WorkSpace/Prefabs/UI/LevelUp/*_Skill.prefab` | Trung bình | Kiểm tra xem thẻ Level Up còn được dùng không. Nếu còn thì gán lại. |
| Icon buff (`1bf4daad…`) và script (`c209b4b4…`) | `_WorkSpace/Resources/LevelUpgrade/BuffForChar/RedPanda/Multishot Damage.asset` | Thấp | Có vẻ là dữ liệu từ dự án khác (RedPanda). Có thể xoá. |
| Prefab SDK ByteBrew (`1aefd012…`) | `NQTrung/Prefabs/Analystic/AnalysticManager.prefab` | Thấp, không phải art | SDK đã bị gỡ. Nếu không dùng ByteBrew nữa thì bỏ prefab này. |
| Script trên material (`d0353a89…`) | `Roll_BG.mat`, 4 material `light_*` trong `Snek_VFX` | Thấp | Thường do thiếu package hiệu ứng UI. Material vẫn hiển thị được. |
| Script cài đặt (`bb0e4994…`, `eb5b5e33…`) | `AddressableAssetsData/.../BuildScriptVirtualMode.asset`, `ProjectSettings/UISoftMask.asset` | Thấp | Phiên bản Addressables hoặc UISoftMask đã thay đổi. Không ảnh hưởng hình ảnh. |

## 4. Có data nhưng chưa có art riêng

| Nội dung | Hiện trạng |
|---|---|
| Boss DeathStar (`DeadStarBosses`, `DeathStar`) | Prefab chỉ có một SpriteRenderer dùng tạm `Star.png`, không có animation Spine như 3 boss chính. Cần art và animation riêng. |
| MiniBoss 1, 2, 3 | Cả 3 dùng tạm `Star.png`. Cần art riêng. |
| Ba boss Spine (Rogue Pulsar, Solar Eater, Void Leviathan) | Đã có art và animation. SpriteRenderer gốc trỏ `Black_hole4.png`, sẽ tự nối lại sau khi khôi phục mục 1. Nên kiểm tra xem đây có phải ảnh thừa không. |

## 5. Không phải lỗi tham chiếu, nhưng còn thiếu để hoàn thiện

- **Phong cách chưa đồng bộ:** tàu người chơi (`Sprites/Space_ship`), entity và tàu alien vẫn là sprite cũ cỡ vài KB, trong khi UI và enemy đã làm lại theo bộ `Remake`.
- **Enemy chưa chốt bản:** có cả `NewEnemy/Recolored` (12,6 MB) và `NewEnemy/Simplified` (9,5 MB). Mỗi ảnh khoảng 1 MB, nặng cho mobile. Nên chọn một bộ và giảm kích thước.
- **Âm thanh:** chưa có nhạc riêng cho trận boss, chưa có SFX riêng cho từng boss, chưa có âm thanh khi tiến hoá.
- **Dọn dẹp:** commit `2ea78c2d` cũng xoá `Spine Examples` nhưng vẫn còn 7 asset bị tham chiếu, nhiều khả năng từ các scene demo của Spine. Chúng không thuộc game, có thể xoá luôn các scene demo đó.

## Thứ tự xử lý đề xuất

Sprite hành tinh bị xoá có chủ ý và gần như không hiện trong game (xem mục 0), nên không cần khôi phục. Chỉ cần dọn các tham chiếu thừa cho sạch.

1. Sửa 2 file `.meta` còn xung đột (mục 2).
2. Chạy thử để xác nhận font TMP, ô trắng trong bảng Level Up và tia laser của Solar Eater. Sửa những gì thực sự hiện sai.
3. Gán ảnh mới cho ảnh người chơi ở menu (`SetImagePlayer`) và `ListButtons`, hoặc bỏ các tham chiếu cũ.
4. Lên danh sách đặt vẽ art cho DeathStar, 3 MiniBoss và tàu người chơi. Các boss này hiện đang mượn `Planet5.png` (mục 4 và 5).
5. Dọn các asset không dùng trong build (cuối mục 0).
