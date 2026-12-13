# ASTRAL NOMAD

**Game hành động sinh tồn 2D trong không gian, làm bằng Unity Engine cho điện thoại Android.**

![Astral Nomad](Docs/images/banner.png)

![Unity](https://img.shields.io/badge/Unity-6000.3.9f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-.NET-512BD4?logo=csharp)
![Android](https://img.shields.io/badge/Android-10%2B%20(API%2029)-3DDC84?logo=android&logoColor=white)
![Orientation](https://img.shields.io/badge/M%C3%A0n%20h%C3%ACnh-d%E1%BB%8Dc%201080%C3%971920-blue)

---

## Thông tin đồ án

| | |
|---|---|
| **Đề tài** | Xây dựng game 2D Astral Nomad bằng Unity Engine |
| **Tên tiếng Anh** | Building the 2D Game "Astral Nomad" Using Unity |
| **Loại** | Đồ án tốt nghiệp, học kỳ 1 năm học 2026 – 2027 |
| **Trường** | Trường Công nghệ Thông tin và Truyền thông, Đại học Công nghiệp Hà Nội (HaUI) |
| **Ngành** | Kỹ thuật phần mềm |
| **Giảng viên hướng dẫn** | ThS. Vũ Minh Yến |
| **Sinh viên** | Nguyễn Quốc Trung, mã sinh viên 2022602365, lớp 2022DHKTPM02 (K17) |

---

## Giới thiệu

Mặt Trời đang suy tàn. Người chơi điều khiển một thiên thể mang sự sống cuối cùng của nhân loại, rời quỹ đạo cũ và lang thang qua các thiên hà để tìm đường sống.

Thiên thể lớn dần nhờ hút mảnh **Stardust**, đổi hình dạng qua **5 bậc tiến hóa** và kéo các thiên thể khác vào quỹ đạo của mình làm **vệ tinh**. Mỗi vệ tinh đặt ra một lựa chọn:

- **Giữ lại** để vệ tinh cùng bắn Enemy và sinh tàu hỗ trợ, nhưng phải trả giá bằng chỉ số.
- **Thôn phệ** để lớn nhanh hơn và hồi phục ngay giữa trận, nhưng mất đi hỏa lực đã tích lũy.

Hành trình gồm **3 thiên hà**, mỗi thiên hà **10 màn**. Màn nào cũng kết thúc bằng một Boss, và màn 10 của mỗi thiên hà là Boss cuối: **Solar Eater**, **Rogue Pulsar** và **Void Leviathan**.

![Ảnh trong game](Docs/images/screenshots.png)

---

## Tính năng chính

- **Tiến hóa theo khối lượng:** nhặt Stardust để tăng khối lượng. Đủ ngưỡng thì lên bậc, đổi hình dạng và mạnh hơn.
- **Vệ tinh và thôn phệ:** vệ tinh quay quanh người chơi theo quỹ đạo và tự bắn. Từ cấp 2, vệ tinh sinh thêm tàu Fighter đánh cùng phe. Nút **Consume** thôn phệ một vệ tinh để đổi lấy khối lượng.
- **Enemy theo đợt:** Enemy được sinh theo từng giai đoạn của màn, tấn công bằng va chạm hoặc bằng đạn.
- **Boss có kỹ năng riêng:** 3 Boss cuối, mỗi con có mẫu đạn và kỹ năng khác nhau.
- **Nâng cấp hai tầng:**
  - *Trong lượt:* khi lên cấp, người chơi chọn 1 trong các thẻ nâng cấp. Thẻ chỉ có tác dụng đến hết lượt.
  - *Ngoài lượt:* dùng vật chất tối để mua nâng cấp lâu dài, giữ cho các lượt sau.
- **Nhiệm vụ và bản đồ thiên hà:** mở khóa màn theo tiến trình, có nhiệm vụ và phần thưởng.
- **Lưu và khôi phục tiến trình:** lưu cả các vệ tinh người chơi đang giữ.
- **Âm thanh:** nhạc nền và hiệu ứng âm thanh theo từng sự kiện trong game.

## Điều khiển

Game chơi hoàn toàn bằng cảm ứng, ở màn hình dọc:

| Thao tác | Tác dụng |
|---|---|
| Kéo cần điều khiển ảo | Di chuyển thiên thể |
| Chạm nút **Consume** | Thôn phệ một vệ tinh để lấy khối lượng |
| (tự động) | Thiên thể và vệ tinh tự bắn, người chơi không phải ngắm |

---

## Công nghệ sử dụng

| Thành phần | Vai trò |
|---|---|
| **Unity 6** (6000.3.9f1) | Game engine, dựng bản Android bằng IL2CPP |
| **C#** | Ngôn ngữ lập trình |
| **DOTween** | Hiệu ứng chuyển động cho giao diện và đối tượng |
| **Spine Runtime** | Hoạt ảnh xương cho Boss |
| **Joystick Pack** (Fenerax Studios) | Cần điều khiển ảo trên màn hình cảm ứng |
| **UniBulletHell** | Sinh mẫu đạn cho Enemy và Boss |
| **Serialized Collections** | Hiển thị và chỉnh Dictionary trong Inspector |

### Mẫu thiết kế áp dụng

| Mẫu | Dùng ở đâu |
|---|---|
| **Singleton** | Các lớp điều phối như GameManager, SaveManager |
| **Observer** | Truyền sự kiện giữa các hệ thống, ví dụ cập nhật HUD khi chỉ số thay đổi |
| **Object Pool** | Tái sử dụng đối tượng chiến đấu, đạn, thẻ nâng cấp và mảnh Stardust |
| **Máy trạng thái hữu hạn (FSM)** | Trạng thái của trò chơi, hành vi của Enemy và Boss |
| **Strategy** | Mỗi đòn đánh của Boss là một lớp cài đặt `IBossAbility`, nên thêm đòn mới chỉ cần thêm một lớp |

### Kiến trúc

Mã nguồn chia thành 4 tầng. Tầng trên gọi trực tiếp xuống tầng dưới, còn tầng dưới báo ngược lên bằng sự kiện (Observer):

```
Giao diện   HUDSystem · OpenPanel · InGamePanel · Win/LosePanel
    │  ▲
Điều phối   GameManager · StageSystem · LevelBattleSystem · QuestSystem
    │  ▲
Lối chơi    Player · Enemy/Boss · DynamicOrbitLink · Object Pool
    │  ▲
Dữ liệu     ChapterDataConfig · CharacterInfo · JsonLoader · SaveManager
```

---

## Cấu trúc thư mục

Phần mã nguồn của game nằm chủ yếu ở:

```
Assets/
├── Scenes/Main.unity        Scene chính (scene duy nhất trong Build Settings)
├── Script/                  Mã nguồn gameplay
│   ├── Player/              Thiên thể người chơi, kỹ năng, nhiệm vụ
│   ├── Boss/                SolarEater · RoguePulsar · VoidLeviathan
│   ├── Enemy/               EnemyChaser · EnemyShooter · EnemyDeployer
│   ├── Bot_SpaceShip/       Tàu địch, tàu hỗ trợ, hệ thống phòng thủ
│   ├── Gravity/             Lực hút và quỹ đạo vệ tinh
│   ├── Objects/             Vật thể trong màn chơi
│   ├── Stardust/            Mảnh vật chất rơi ra khi phá vật thể
│   ├── Quests/              Hệ thống nhiệm vụ
│   ├── Save/                Lưu và khôi phục tiến trình
│   ├── Tutorial/            Hướng dẫn chơi lần đầu
│   ├── UI/                  Giao diện
│   └── ...
├── _WorkSpace/
│   ├── Scripts/             Battle · Config · LevelUpgrade · Skill · UI
│   └── Resources/           GameConfig, cấu hình nâng cấp
└── NQTrung/                 Script và prefab bổ sung
```

Các thư mục còn lại trong `Assets/` (Spine, JMO Assets, UniBulletHell, Plugins…) là thư viện và tài nguyên của bên thứ ba.

---

## Cài đặt và chạy

### Yêu cầu

- **Unity 6000.3.9f1**, có module **Android Build Support**
- **Git LFS**, vì các file lớn được lưu bằng Git LFS

### Các bước

1. Clone repo (cần cài Git LFS trước):

   ```bash
   git lfs install
   git clone https://github.com/trungit-lab/Astral-Nomad.git
   ```

2. **Sửa đường dẫn package.** `Packages/manifest.json` đang trỏ tới thư mục `OfflinePackages` bằng đường dẫn tuyệt đối trên máy gốc. Nếu clone sang chỗ khác, thay mọi chuỗi

   ```
   file:D:/Unity/UIOracleIsolation/2026-10-10-A01/OfflinePackages/
   ```

   bằng

   ```
   file:../OfflinePackages/
   ```

   trong `Packages/manifest.json`, và sửa tương tự trong `Packages/packages-lock.json`.

3. Mở thư mục dự án bằng Unity Hub, chọn đúng phiên bản 6000.3.9f1.
4. Mở scene `Assets/Scenes/Main.unity` rồi bấm **Play**. Nên đặt cửa sổ Game ở tỉ lệ dọc 1080 × 1920.
5. Để dựng bản Android: **File → Build Profiles → Android → Build**. Mức API tối thiểu là 29 (Android 10).

---

## Kiểm thử

Kết quả kiểm thử được trình bày đầy đủ trong chương 3 của báo cáo:

| Nhóm ca kiểm thử | Số ca | Đạt |
|---|---:|---:|
| Đơn vị (DV01–DV05) | 5 | 5 |
| Giá trị biên (BG01–BG08) | 8 | 8 |
| Hệ thống (HT01–HT13) | 13 | 13 |
| Phi chức năng (PN01–PN02) | 2 | 2 |
| **Tổng** | **28** | **28** |

- 11 yêu cầu YC01–YC11 đều có ca kiểm thử tương ứng trong ma trận truy vết.
- Quá trình kiểm thử phát hiện 5 lỗi (L01–L05), cả 5 lỗi đều đã được sửa.
- Sau khi sửa, 22 ca tự động viết bằng Unity Test Framework (gồm cả các ca tái hiện lỗi) được chạy lại và đều đạt.

---

## Hạn chế và hướng phát triển

**Hạn chế hiện tại**

- Hiệu năng mới được đo trong Unity Editor trên máy tính, chưa đo trên điện thoại cấu hình thấp.
- Tiến trình đang được lưu ở dạng nhị phân, chưa chuyển sang JSON.
- Độ khó chưa được đánh giá qua khảo sát người chơi thật.

**Hướng phát triển**

- Kiểm thử trên nhiều điện thoại Android và với nhóm người chơi thử.
- Mở rộng kiểm thử tự động cho các ca kiểm thử hệ thống.
- Cân bằng độ khó dựa trên dữ liệu chơi thử, có thể thử nghiệm A/B.
- Thêm màn chơi và Boss mới dựa trên cấu trúc kỹ năng Boss đã có.
- Phát hành trên Google Play và App Store.

---

## Bản quyền

Mã nguồn game do sinh viên viết để phục vụ đồ án tốt nghiệp. Các thư viện và tài nguyên của bên thứ ba (Spine, DOTween, UniBulletHell, Joystick Pack, Serialized Collections, các gói hiệu ứng, hình ảnh, âm thanh…) thuộc về tác giả của chúng và tuân theo giấy phép riêng của từng gói.
