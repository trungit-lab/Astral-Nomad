# Brief: test tổng thể client (mọi chức năng) và báo cáo test

Đây là game không gian 2D cho mobile, đồ án tốt nghiệp, Unity 6000.3.9f1. Hạn là Chủ nhật. Phiên sửa đã cân lại boss, nhịp game, chỉ số và chapter 1 (các bước A–F trong `Reports/ImprovementPlan.md`), nhưng mới chỉ test việc boss có xuất hiện hay không. Phiên này phải **test toàn bộ chức năng của client như người chơi thật** rồi viết báo cáo test. **Chỉ test và báo cáo, không sửa game.**

## Nhánh và thư mục
- Bạn chạy trong worktree riêng, trên nhánh test tách từ `claude/workspace`.
- Phiên sửa vẫn đang làm bước F trên `claude/workspace`, ở thư mục `D:\Unity\UIOracleIsolation\2026-10-10-A01-claude`. **Đừng sửa thư mục đó.**
- Khi commit "Step F" xuất hiện trên `claude/workspace` (kiểm tra bằng `git log claude/workspace --oneline`), chạy `git merge --ff-only claude/workspace` vào nhánh của bạn trước khi chạy test thật.
- Nếu phiên sửa còn commit thêm sau đó thì merge tiếp, để luôn test đúng bản mới nhất.
- Không đụng nhánh `main`, không push.

## Không để hai Unity đè save của nhau
Hai bản Unity cùng tên công ty và sản phẩm sẽ dùng chung PlayerPrefs và `Application.persistentDataPath`.
- **Không chạy PlayMode test khi còn tiến trình Unity nào đang mở thư mục `...-A01-claude`.** Kiểm tra bằng:

  ```powershell
  Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" | Select-Object CommandLine
  ```
- Trước khi chạy, sao lưu save của người dùng: PlayerPrefs trong registry `HKCU\Software\<CompanyName>\<ProductName>` lấy từ `ProjectSettings`, và các file trong persistentDataPath (xem `SaveManager`). Chạy xong phải khôi phục đúng như cũ.
- Lần mở đầu tiên của worktree phải import toàn bộ asset, mất lâu. Hãy chạy nền và chờ.
- Lệnh Unity CLI có trong `Reports/FixSession_Brief.md`. PlayMode cần đồ hoạ để chụp màn hình, nên **không dùng `-nographics`**.
- Unity tự sửa file ngoài phạm vi khi import (`.meta` của Facebook SDK, `ProjectSettings.asset`, Spine atlas…): đợi Unity thoát rồi revert đúng tên file. Không commit các file đó.

## Cách test
Viết PlayMode test và bot, đặt tạm trong `Assets/Tests/ClientTest/` với asmdef riêng. Test đi qua **đúng đường của người chơi**:
- Bấm nút UI qua `Button.onClick.Invoke()` hoặc qua EventSystem.
- Điều khiển nhân vật qua đúng đường input mà `Player` đọc.

Bot **không được gian lận**:
- Không bất tử.
- Không dùng `CheatEntity` hay `GodSpawn`.
- Không sửa chỉ số hay data.
- Không dịch chuyển tức thời người chơi.
- Không ghi vào ScriptableObject khi chạy (Play Mode có thể lưu thay đổi xuống đĩa).

Chụp màn hình mỗi ca test vào `Reports/ClientTest/<mã-ca>/`. Ghi mọi exception và lỗi trong log.

## Danh sách chức năng cần test
Mỗi ca ghi: mã, các bước, kết quả mong đợi, kết quả thực tế, Đạt hoặc Không đạt, bằng chứng (ảnh hoặc dòng log).

1. **Khởi động lần đầu (save mới):** vào game không lỗi, tutorial chạy (`TutorialStageSystem`, `TutorialLogic`) và đi hết được tới cuối. Lưu ý scene đang để `isIgnoreTutorial`, nên ghi lại tutorial có thực sự chạy hay không.
2. **Menu chính và chọn màn:** `OpenPanel`, `MapPanel`, `LevelItem`.
   - Chuyển 3 chapter.
   - Level bị khoá không vào được.
   - Thắng level n thì mở level n+1.
   - Boss hiển thị đúng theo phase: MiniBoss 1 ở level 1–4, MiniBoss 2 ở level 5–9, Solar Eater ở level 10.
3. **Chơi chapter 1 từ level 1 đến 10 (bot chơi thật):**
   - Mỗi level 2 lần. Level 1 chạy tốc độ thật (`timeScale` 1). Các level khác chạy tốc độ 3 và ghi rõ điều đó.
   - Giới hạn 12 phút thời gian game mỗi lần.
   - Ghi: thắng hay thua, lúc boss xuất hiện, thời gian đánh boss, cấp Star đạt được, máu thấp nhất, số enemy hạ, thời gian frame trung bình và tệ nhất.
   - Nếu thua cả 2 lần thì ghi "kẹt ở level n", rồi mở khoá level tiếp bằng save để test tiếp, và ghi rõ là đã mở khoá.
4. **Trong trận:**
   - Nhặt stardust, hút thiên thạch, lên cấp Star.
   - Bảng Level Up và chọn thẻ (`LevelupUI`, `SkillUIItem`). Kiểm tra có ô trắng `Image1` không.
   - Vệ tinh và quỹ đạo (`AddSatellites`, `Orbit1`, `Orbit2`).
   - Tàu alien.
   - Cảnh báo vùng nguy hiểm (`Fx_DangerZone`).
   - Boss: cutscene, arena, kỹ năng, pha nổi giận khi máu dưới 50%, tia laser của Solar Eater.
   - Thắng: `WinPanel`, phần thưởng. Thua: `LosePanel`, hồi sinh nếu có (`BasicReSpawn`).
5. **Tạm dừng / Tiếp tục:** Codex từng ghi nhận lỗi "nút Continue để game kẹt ở trạng thái Pause". Test kỹ: tạm dừng, tiếp tục, xác nhận `gameTimer` vẫn chạy và boss vẫn ra đúng giờ.
6. **Nâng cấp vĩnh viễn:** `UpgradePanel`, `UpgradeCard`, 9 loại trong `Assets/Data/**/UpgradeCard`. Kiểm tra mua, trừ tiền, chỉ số trong trận có tăng thật không.
7. **Nhiệm vụ** (`QuestSystem`, `QuestPanel`, các Quest1–4) và **thành tựu** (`AchivementManager`, `AchivementPanel`): tiến độ có tăng khi chơi, nhận thưởng được, không nhận được hai lần.
8. **Cài đặt:** `SettingUI`, `ControlMusicSFX`. Bật/tắt nhạc và SFX, đổi ngôn ngữ (`LanguageUI`, Localization). Thoát vào lại thì giá trị vẫn được giữ.
9. **Lưu và tải** (`SaveManager`): thoát giữa chừng rồi vào lại, tiến độ level, tiền, nâng cấp và nhiệm vụ còn đúng.
10. **Âm thanh:** nhạc menu, nhạc trong trận, nhạc boss, SFX bắn, trúng, nổ, thắng, thua có phát (kiểm tra `AudioSource.isPlaying` và clip). Ghi lại chỗ nào im lặng.
11. **Hiển thị:** chữ TMP có đúng font không (đã gán lại ở bước F). Có ảnh nào hiện ô trắng hoặc ô hồng không. Đối chiếu với `Reports/MissingArt_Report.md`.
12. **Bản phát hành:** nút và bảng Cheat có lộ ra cho người chơi không. Firebase, Facebook, Analytics khi không có mạng có gây lỗi hoặc treo không.
13. **Build Windows smoke test (nếu kịp):**
    - Build bằng `-buildWindows64Player` ra thư mục ngoài repo, ví dụ `D:\Unity\Builds\ClientTest`.
    - Chạy 2 phút với `-logFile`, xác nhận không crash.
    - Không build Android, vì có thể đụng keystore.

## Thiết kế test case theo chuẩn (làm TRƯỚC khi viết code test)
Theo cấu trúc IEEE 829 / ISO/IEC/IEEE 29119-3 và kỹ thuật thiết kế của ISTQB. Đây là đồ án tốt nghiệp, nên tài liệu phải dùng được ngay trong báo cáo đồ án.

1. **Kế hoạch test** (`Reports/ClientTest/TestPlan.md`):
   - Mục tiêu, phạm vi (test gì, không test gì), môi trường (Unity 6000.3.9f1, Windows, batchmode PlayMode, độ phân giải), dữ liệu test.
   - Tiêu chí bắt đầu và kết thúc, ví dụ: 100% ca ưu tiên Cao đã chạy, không còn lỗi mức Chặn.
   - Rủi ro, giới hạn của test tự động.
2. **Danh sách yêu cầu và chức năng** (`R01`, `R02`…): rút từ 13 nhóm chức năng ở trên và từ code. Mỗi yêu cầu viết một câu, kiểm chứng được.
3. **Đặc tả test case** (`Reports/ClientTest/TestCases.md`, kèm `TestCases.csv` mở được bằng Excel). Mỗi ca gồm các cột:

   Mã (`TC-<nhóm>-<số>`, ví dụ `TC-MENU-03`) | Yêu cầu liên quan | Tiêu đề | Kỹ thuật thiết kế | Mức ưu tiên (Cao/Trung bình/Thấp) | Điều kiện trước | Dữ liệu test | Các bước | Kết quả mong đợi | Kết quả thực tế | Trạng thái (Đạt/Không đạt/Bị chặn/Không test được) | Tự động hay thủ công | Bằng chứng.

   Dùng đúng kỹ thuật cho từng loại:
   - **Phân vùng tương đương và giá trị biên:** ngưỡng khối lượng lên cấp (249/250/251, 2999/3000), HP boss về 0, đúng 50% HP (pha nổi giận), mốc thời gian phase boss (179/180/181 s), level 0/9/10 khi chọn stage (n vượt danh sách).
   - **Chuyển trạng thái:** sơ đồ trạng thái game Menu → Playing → Pause → Playing → Win/Lose → Menu, có cả chuyển sai (Pause rồi thoát, thua lúc đang có bảng Level Up). Mỗi cạnh của sơ đồ có ít nhất 1 ca.
   - **Bảng quyết định:** mở khoá level (thắng/thua × level cuối/không), nhận thưởng quest (đã xong/chưa xong × đã nhận/chưa nhận).
   - **Use case / end-to-end:** chơi chapter 1 từ đầu đến cuối.
   - **Test hồi quy** cho từng thay đổi A–F của phiên sửa.
   - **Kiểm tra khói (smoke) và phi chức năng:** khởi động, frame time, build Windows.
4. **Ma trận truy vết** (`Reports/ClientTest/Traceability.md`): yêu cầu × test case. Yêu cầu nào chưa có ca thì ghi rõ.
5. **Báo cáo lỗi**, mỗi lỗi một mục `BUG-xx`: tiêu đề, mức độ (Chặn/Cao/Trung bình/Thấp), độ ưu tiên, môi trường, các bước tái hiện, kết quả mong đợi, kết quả thực tế, tần suất (ví dụ 2/2 lần), ảnh, log, test case liên quan.
6. **Báo cáo tổng kết test** (`Reports/ClientTest_Report.md`):
   - Số ca theo trạng thái và theo nhóm, tỉ lệ đạt.
   - Độ bao phủ yêu cầu.
   - Số lỗi theo mức độ.
   - Đánh giá có đạt tiêu chí kết thúc không.
   - Khuyến nghị trước khi nộp.
7. **Đồ án:** tìm mục 3.3 của tài liệu đồ án có các ca `KT01`–`KT08` đang để "Chờ chạy", trong các thread Codex ở `C:\Users\trung\.codex\sessions`, hoặc hỏi người dùng nếu không thấy. Mỗi ca KT phải ánh xạ tới test case tương ứng và có kết quả thực tế. Chỉ đọc tài liệu đồ án, **không sửa file Word của người dùng**.

## Sau khi chạy
- Chép mã test và bot vào `Reports/ClientTest/source/`, rồi **xoá khỏi `Assets`**. Người dùng không muốn để test tạm trong dự án.
- Khôi phục save của người dùng. Chạy `git status` để chắc `Assets`, `ProjectSettings`, `Packages` sạch.
- Viết `Reports/ClientTest_Report.md` gồm:
  1. Tóm tắt: số ca Đạt, Không đạt, Không test được.
  2. Bảng chi tiết các ca.
  3. Bảng chapter 1 (10 level × 2 lần chơi).
  4. Lỗi tìm được, xếp theo mức độ (Chặn / Cao / Trung bình / Thấp), mỗi lỗi kèm cách tái hiện, ảnh và log.
  5. Nhận xét nhịp game và độ khó sau khi sửa.
  6. Giới hạn của test: những gì bot hoặc test tự động không kiểm được, ví dụ cảm giác điều khiển, nghe âm thanh thật, UI trên điện thoại.
- Commit **chỉ thư mục `Reports/`** bằng `git add -f`. Commit message bằng tiếng Anh, kết thúc bằng dòng Co-Authored-By của model bạn đang dùng.
