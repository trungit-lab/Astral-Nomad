# -*- coding: utf-8 -*-
"""Test design source (requirements + test cases) for the client test.
Run `python -I build_docs.py` to generate Requirements.md, TestCases.md, TestCases.csv, Traceability.md.
Results are merged from ../results/results.json (written by the PlayMode run + post-processing)."""

GROUPS = {
    "BOOT": "Khởi động", "TUT": "Tutorial", "MENU": "Menu chính", "MAP": "Chọn chapter / level",
    "STATE": "Chuyển trạng thái", "PLAY": "Chơi chapter 1 (bot)", "COMB": "Trong trận", "PAUSE": "Tạm dừng / Tiếp tục",
    "UPG": "Nâng cấp vĩnh viễn", "QUEST": "Nhiệm vụ", "ACH": "Thành tựu", "SET": "Cài đặt", "SAVE": "Lưu / Tải",
    "AUDIO": "Âm thanh", "DISP": "Hiển thị", "REL": "Bản phát hành", "BUILD": "Build Windows", "PERF": "Hiệu năng",
    "REG": "Hồi quy A–F",
}

# (id, text, group)
REQS = [
    ("R01", "Game khởi động vào scene Main không phát sinh exception và ở trạng thái Menu với OpenPanel hiển thị.", "BOOT"),
    ("R02", "Với save mới, game tạo file save với giá trị mặc định (mapIndex 0, level 0, mọi nâng cấp Lv1, tiền 0).", "BOOT"),
    ("R03", "Tutorial (TutorialStageSystem/TutorialLogic) chạy từ save mới và đi hết các bước tới cuối khi không bị bỏ qua.", "TUT"),
    ("R04", "Cờ isIgnoreTutorial của StageSystem quyết định tutorial có chạy hay không; hành vi thực tế phải nhất quán với cờ.", "TUT"),
    ("R05", "OpenPanel có 4 nút (Play, Quest, Achievement, Upgrade) hoạt động; Play mở MapPanel khi không ở tutorial.", "MENU"),
    ("R06", "Nút Upgrade bị khoá và báo NotifyPanel khi chưa qua level 3 của Galaxy 1; mở được từ level 3 trở đi.", "MENU"),
    ("R07", "MapPanel hiển thị 3 chapter; chỉ chapter đã mở khoá mới chọn được; Next/Prev chuyển chapter; Back về OpenPanel.", "MAP"),
    ("R08", "Level bị khoá (chỉ số > level đã mở) không bấm vào được; level đã mở bấm được.", "MAP"),
    ("R09", "Bấm level n nạp đúng bộ stage DataStage-n (n vượt danh sách thì dùng bộ cuối, không ném lỗi).", "MAP"),
    ("R10", "Boss theo level chapter 1: MiniBoss 1 ở level 1–4, MiniBoss 2 ở level 5–9, Solar Eater ở level 10.", "MAP"),
    ("R11", "Thắng level n mở level n+1 (không bao giờ hạ tiến độ); thua không mở; thắng level cuối mở chapter kế.", "MAP"),
    ("R12", "Vòng đời trạng thái game: Menu → InGame → Pause → InGame → Win/GameOver → Menu; mỗi chuyển hợp lệ cho trạng thái và timeScale đúng.", "STATE"),
    ("R13", "Chuyển trạng thái bất thường (Pause rồi thoát, thua khi bảng Level Up đang mở) không làm game kẹt hay lỗi.", "STATE"),
    ("R14", "Phase trong stage chuyển đúng mốc thời gian dữ liệu; phase boss ở 150–180 s đồng hồ trận.", "COMB"),
    ("R15", "Boss xuất hiện đúng một lần ở phase cuối, có cutscene và arena, thanh máu boss hiển thị.", "COMB"),
    ("R16", "Boss giết được: HP về 0 tăng KillBoss và kết thúc trận bằng Thắng; HP > 0 thì chưa thắng.", "COMB"),
    ("R17", "Boss vào pha nổi giận khi HP hiện tại ≤ 50% HP gốc (khoảng nghỉ chiêu giảm một nửa).", "COMB"),
    ("R18", "Boss dùng kỹ năng; Solar Eater bắn tia laser; vùng nguy hiểm (Fx_DangerZone) hiển thị cảnh báo.", "COMB"),
    ("R19", "Người chơi di chuyển bằng joystick theo đúng đường input; tốc độ không vượt maxSpeed.", "COMB"),
    ("R20", "Nhặt Stardust cộng khối lượng và bộ đếm quest/stage đúng một lần mỗi mảnh.", "COMB"),
    ("R21", "Ngưỡng khối lượng lên cấp Star: 250 / 750 / 1500 / 3000; lên cấp đổi chỉ số và sprite.", "COMB"),
    ("R22", "Lên cấp mở bảng Level Up (timeScale 0), chọn thẻ áp buff, game tiếp tục; không có ô trắng Image1.", "COMB"),
    ("R23", "Vệ tinh (planet/meteor) liên kết quỹ đạo quanh Star, bị giới hạn bởi TotalUnit; tàu alien sinh ra và bị hạ được.", "COMB"),
    ("R24", "Thắng hiện WinPanel và cộng thưởng = khối lượng/10; thua hiện LosePanel và cộng thưởng = khối lượng/20 đúng một lần.", "COMB"),
    ("R25", "Các nút trên WinPanel/LosePanel hiển thị và dùng được (Replay, Map, Next).", "COMB"),
    ("R26", "Tạm dừng dừng thời gian game; Tiếp tục khôi phục trạng thái InGame, timeScale ≥ 1, gameTimer chạy tiếp.", "PAUSE"),
    ("R27", "Sau nhiều lần Tạm dừng/Tiếp tục boss vẫn ra đúng giờ theo gameTimer.", "PAUSE"),
    ("R28", "Mua nâng cấp trừ đúng tiền, tăng level; thiếu tiền hoặc đã tối đa thì không mua được; 9 loại thẻ đều chạy.", "UPG"),
    ("R29", "Chỉ số nâng cấp có hiệu lực thật trong trận (tốc độ, số vệ tinh…).", "UPG"),
    ("R30", "Nhiệm vụ: tiến độ tăng khi chơi; chỉ nhận thưởng khi hoàn thành và chưa nhận; không nhận hai lần.", "QUEST"),
    ("R31", "Nhiệm vụ ngày đặt lại khi sang ngày mới; trạng thái đã nhận được giữ qua lần mở lại.", "QUEST"),
    ("R32", "Thành tựu hiển thị đủ danh sách, tiến độ cập nhật và được lưu.", "ACH"),
    ("R33", "Bật/tắt nhạc và SFX có hiệu lực ngay (mixer, nguồn phát) và được lưu qua lần mở lại.", "SET"),
    ("R34", "Đổi ngôn ngữ (EN/ES) đổi Locale và được lưu qua lần mở lại.", "SET"),
    ("R35", "Tiến độ level, tiền, nâng cấp và nhiệm vụ được lưu và tải lại đúng; file save hỏng/thiếu không làm crash.", "SAVE"),
    ("R36", "Thoát giữa trận không làm hỏng save và không mở khoá level; tiến độ cũ vẫn còn.", "SAVE"),
    ("R37", "Có nhạc menu, nhạc trong trận, nhạc boss và các SFX (bắn, trúng, nổ, thắng, thua); mọi tên âm thanh khai báo đều có clip.", "AUDIO"),
    ("R38", "Chữ TMP dùng đúng font (không rơi về font mặc định/thiếu); không có ảnh ô trắng hoặc ô hồng ở các màn hình chính.", "DISP"),
    ("R39", "Bản phát hành không để lộ nút/bảng Cheat cho người chơi.", "REL"),
    ("R40", "Firebase, Facebook, Analytics khi không có mạng không gây lỗi hoặc treo game.", "REL"),
    ("R41", "Bản build Windows biên dịch được và chạy 2 phút không crash.", "BUILD"),
    ("R42", "Hiệu năng: thời gian frame trung bình ≤ 33 ms (≥ 30 fps) và frame tệ nhất không gây đứng quá 200 ms trong trận.", "PERF"),
    ("R43", "Các thay đổi A–F của phiên sửa (spawn boss an toàn, boss ở 180 s, chỉ số đã cân, 10 bộ stage, .meta và font) có hiệu lực và không gây lỗi mới.", "REG"),
]

TECH = {
    "EP": "Phân vùng tương đương", "BVA": "Giá trị biên", "ST": "Chuyển trạng thái", "DT": "Bảng quyết định",
    "UC": "Use case / E2E", "REG": "Hồi quy", "SMK": "Smoke", "NF": "Phi chức năng", "EG": "Đoán lỗi (error guessing)",
    "WB": "Hộp trắng (kiểm tra mức thành phần)",
}
HIGH, MID, LOW = "Cao", "Trung bình", "Thấp"
AUTO, MANUAL = "Tự động", "Thủ công"

CASES = []


def tc(id, reqs, title, tech, prio, pre, data, steps, expected, auto=AUTO):
    CASES.append(dict(id=id, reqs=reqs, title=title, tech=" + ".join(TECH[t] for t in tech.split("+")), prio=prio,
                      pre=pre, data=data, steps=steps, expected=expected, auto=auto))


# ---------------------------------------------------------------- BOOT
tc("TC-BOOT-01", ["R01"], "Khởi động Main với save mới", "SMK", HIGH, "Không có file save, PlayerPrefs sạch", "—",
   "1) Xoá save. 2) Nạp scene Main. 3) Chờ 2 giây. 4) Đọc GameManager.gameCurrentState, OpenPanel, log.",
   "Không có exception; state = Menu; OpenPanel đang hiển thị; có nhạc menu.")
tc("TC-BOOT-02", ["R02"], "Giá trị mặc định của save mới", "EP", HIGH, "Không có file save", "—",
   "1) Xoá save. 2) Nạp Main. 3) Đọc SaveManager.save và file data.ss trên đĩa.",
   "File data.ss được tạo; mapIndex=0; mapLevelIndices toàn 0; 9 nâng cấp = Lv1; ownedDarkMatter=0.")
# ---------------------------------------------------------------- TUT
tc("TC-TUT-01", ["R04"], "Hành vi thực tế của cờ isIgnoreTutorial trong scene", "EG", HIGH, "Save mới, scene Main đang để isIgnoreTutorial", "isIgnoreTutorial theo scene",
   "1) Save mới. 2) Bấm Play ở OpenPanel. 3) Đọc StageSystem.currentGameStageType, MapPanel/StartGame.",
   "Ghi lại tutorial có chạy hay không; hành vi khớp với giá trị cờ (bỏ qua → vào MapPanel/Normal).")
tc("TC-TUT-02", ["R03"], "Chạy tutorial từ save mới đến hết", "UC", HIGH, "Save mới; cờ isIgnoreTutorial bật tạm thời tắt trên instance runtime (không sửa scene)", "isIgnoreTutorial=false",
   "1) Save mới. 2) Tắt cờ trên instance. 3) Bấm Play. 4) Bot làm theo tutorial (di chuyển, ăn stardust…) tới tối đa 8 phút game. 5) Đọc TutorialStageSystem.IsCompleted.",
   "Tutorial đi hết, IsCompleted = true, game chuyển sang lượt thường; không exception.")
# ---------------------------------------------------------------- MENU
tc("TC-MENU-01", ["R05"], "OpenPanel hiển thị đủ 4 nút", "SMK", HIGH, "Save mới", "—",
   "1) Nạp Main. 2) Liệt kê Button trong OpenPanel, kiểm tra interactable.", "Play, Quest, Achievement, Upgrade đều hiện và tương tác được.")
tc("TC-MENU-02", ["R05"], "Play mở MapPanel", "EP", HIGH, "Save mới, isIgnoreTutorial", "—",
   "1) Bấm Play (qua EventSystem). 2) Đọc HUDSystem.GetActivePanel<MapPanel>.", "MapPanel hiển thị, OpenPanel ẩn.")
tc("TC-MENU-03", ["R05"], "Quest rồi quay lại menu", "ST", MID, "Menu", "—",
   "1) Bấm Quest. 2) Đóng QuestPanel. 3) Kiểm tra OpenPanel.", "QuestPanel mở được; khi đóng, OpenPanel hiện lại.")
tc("TC-MENU-04", ["R05", "R32"], "Achievement mở được", "EP", MID, "Menu", "—",
   "1) Bấm Achievement. 2) Đọc AchivementPanel và số mục thành tựu.", "AchivementPanel mở; hiển thị đủ mục.")
tc("TC-MENU-05", ["R06"], "Upgrade bị khoá khi level < 3", "BVA", HIGH, "mapLevelIndices[0] = 2", "levelIndex=2 (biên dưới)",
   "1) Bấm Upgrade.", "NotifyPanel hiện thông báo; UpgradePanel không mở.")
tc("TC-MENU-06", ["R06"], "Upgrade mở khi level = 3", "BVA", HIGH, "mapLevelIndices[0] = 3", "levelIndex=3 (biên)",
   "1) Bấm Upgrade.", "UpgradePanel mở; OpenPanel ẩn.")
tc("TC-MENU-07", ["R07"], "Back từ MapPanel về OpenPanel", "ST", MID, "MapPanel đang mở", "—",
   "1) Bấm Back trên MapPanel.", "OpenPanel hiện; MapPanel ẩn.")
# ---------------------------------------------------------------- MAP
tc("TC-MAP-01", ["R07"], "Save mới: chỉ chapter 1 chọn được", "EP", HIGH, "Save mới", "mapIndex=0",
   "1) Mở MapPanel. 2) Đọc interactable của 3 nút chapter.", "Chapter 1 chọn được; chapter 2, 3 bị khoá.")
tc("TC-MAP-02", ["R07"], "Chuyển 3 chapter bằng Next/Prev", "EP", HIGH, "mapIndex=2 (đã mở cả 3)", "3 chapter",
   "1) Mở MapPanel. 2) Bấm Next 3 lần, Prev 3 lần. 3) Mỗi lần đọc tên chapter, tên boss, GameData.selectedMapIndex.",
   "Đi vòng 0→1→2→0 và ngược lại; tên chapter/boss đúng từng chapter (galaxy-1/2/3).")
tc("TC-MAP-03", ["R08"], "Save mới: level 1 mở, level 2–10 khoá", "EP", HIGH, "Save mới", "mapLevelIndices[0]=0",
   "1) Mở MapPanel. 2) Bấm level 2 qua EventSystem. 3) Bấm level 1 (không khởi động trận trong ca này).",
   "Level 1 interactable; level 2–10 không interactable và bấm không khởi động trận.")
tc("TC-MAP-04", ["R08"], "Số level mở theo tiến độ 0 / 4 / 9", "BVA", HIGH, "mapLevelIndices[0] ∈ {0,4,9}", "0, 4, 9 (biên trên là 9)",
   "1) Với mỗi giá trị nạp save và mở MapPanel. 2) Đếm level interactable.", "Số level mở = giá trị + 1 (1, 5, 10).")
tc("TC-MAP-05", ["R10"], "Boss theo level 1/4/5/9/10 ở chapter 1", "BVA", HIGH, "mapLevelIndices[0]=9", "level 1,4,5,9,10 (biên 4/5, 9/10)",
   "1) Bấm từng level qua UI. 2) Đọc SpawnPlanets.CharacterInfos[Boss].name rồi thoát.",
   "Level 1,4 → MiniBoss 1; level 5,9 → MiniBoss 2; level 10 → Solar Eater.")
tc("TC-MAP-06", ["R09"], "Mỗi level nạp đúng DataStage-n", "BVA", HIGH, "mapLevelIndices[0]=9", "level 1..10; chỉ số 9 (cuối), chỉ số 10/11 (vượt)",
   "1) Bấm từng level 1..10 và đọc StageSystem.stageData.name. 2) Gọi InitGame với chỉ số -1/10/11.",
   "Level n → DataStage-n; chỉ số vượt danh sách không ném lỗi (dùng bộ cuối hoặc giữ nguyên).")
tc("TC-MAP-07", ["R11"], "Bảng quyết định mở khoá level: thắng level giữa", "DT", HIGH, "mapLevelIndices[0]=0, đang ở level 1", "Thắng, level không cuối",
   "1) Vào level 1. 2) Chuyển trạng thái Win. 3) Đọc mapLevelIndices.", "mapLevelIndices[0] = 1 (level 2 mở).")
tc("TC-MAP-08", ["R11"], "Bảng quyết định: thắng level cuối (10)", "DT", HIGH, "mapLevelIndices[0]=9, mapIndex=0, vào level 10", "Thắng, level cuối",
   "1) Vào level 10. 2) Win. 3) Đọc mapIndex, mapLevelIndices.", "mapIndex tăng 1 (chapter 2 mở); không lỗi.")
tc("TC-MAP-09", ["R11"], "Bảng quyết định: thua", "DT", HIGH, "mapLevelIndices[0]=0, đang ở level 1", "Thua, level không cuối",
   "1) Vào level 1. 2) GameOver. 3) Đọc mapLevelIndices.", "mapLevelIndices không đổi.")
tc("TC-MAP-10", ["R11"], "Bảng quyết định: thắng lại level cũ không hạ tiến độ", "DT", MID, "mapLevelIndices[0]=5, chơi lại level 2", "Thắng, level < tiến độ",
   "1) Vào level 2 (chỉ số 1). 2) Win. 3) Đọc mapLevelIndices.", "mapLevelIndices[0] vẫn 5.")
# ---------------------------------------------------------------- STATE
tc("TC-STATE-01", ["R12"], "Menu → InGame bằng nút Play/level", "ST", HIGH, "Menu", "level 1",
   "1) Play → level 1. 2) Đọc state, player.active, StageSystem.isGameRunning.", "state = InGame; Player active; isGameRunning = true; InGamePanel hiện.")
tc("TC-STATE-02", ["R12"], "InGame → Pause (nút cài đặt)", "ST", HIGH, "Đang chơi", "—",
   "1) Bấm nút Setting trong InGamePanel. 2) Đọc state, timeScale, gameTimer sau 1 s thực.", "state = Pause; timeScale = 0; gameTimer đứng yên.")
tc("TC-STATE-03", ["R12", "R26"], "Pause → InGame (nút Continue)", "ST", HIGH, "Đang Pause", "—",
   "1) Bấm Continue. 2) Chờ 1 s thực. 3) Đọc state, timeScale, gameTimer.", "state = InGame; timeScale > 0; gameTimer tăng.")
tc("TC-STATE-04", ["R12", "R24"], "InGame → Win", "ST", HIGH, "Đang chơi", "Win",
   "1) Đưa game tới Win (ChangeGameState(Win) – ca mức trạng thái). 2) Đọc WinPanel.", "WinPanel hiển thị; InGamePanel ẩn; Player ẩn.")
tc("TC-STATE-05", ["R12", "R24"], "InGame → GameOver", "ST", HIGH, "Đang chơi", "GameOver",
   "1) Người chơi chết (TakeDamage đúng bằng HP). 2) Đọc LosePanel, state.", "state = GameOver; LosePanel hiển thị; InGamePanel ẩn.")
tc("TC-STATE-06", ["R12", "R25"], "Win → Menu (nút Map)", "ST", MID, "WinPanel hiển thị", "—",
   "1) Bấm nút Map trên WinPanel. 2) Chờ scene nạp lại. 3) Đọc state.", "Về scene Main ở Menu; timeScale hợp lệ.")
tc("TC-STATE-07", ["R12", "R25"], "Lose → Menu (nút Map)", "ST", MID, "LosePanel hiển thị", "—",
   "1) Bấm nút Map trên LosePanel. 2) Đọc state.", "Về Menu; không exception.")
tc("TC-STATE-08", ["R12", "R25"], "Lose → InGame (Replay)", "ST", HIGH, "LosePanel hiển thị", "—",
   "1) Bấm Replay. 2) Chờ nạp scene. 3) Đọc state, stageData.", "Vào lại đúng level; state = InGame.")
tc("TC-STATE-09", ["R12", "R25"], "Win → level kế (nút Next)", "ST", HIGH, "Thắng level 1", "—",
   "1) Bấm Next trên WinPanel. 2) Đọc selectedLvIndex, stageData.", "Vào level 2 với DataStage-2; state = InGame.")
tc("TC-STATE-10", ["R13"], "Pause rồi Save&Exit (chuyển sai: thoát khi đang Pause)", "ST", HIGH, "Đang Pause", "—",
   "1) Pause. 2) Bấm Save&Exit. 3) Đọc timeScale, state sau khi scene nạp.", "Về Menu; timeScale > 0; game không đứng im.")
tc("TC-STATE-11", ["R13"], "Thua khi bảng Level Up đang mở", "ST+EG", HIGH, "Đang chơi, bảng Level Up mở (timeScale 0)", "—",
   "1) Gây lên cấp để mở bảng. 2) Khi bảng mở, người chơi chết. 3) Đọc LosePanel, timeScale.", "Hiện LosePanel; không kẹt timeScale 0 sau khi chọn nút; không exception.")
tc("TC-STATE-12", ["R13"], "Mở Setting khi bảng Level Up đang mở", "ST+EG", MID, "Bảng Level Up mở", "—",
   "1) Mở bảng Level Up. 2) Bấm nút Setting. 3) Continue. 4) Chọn thẻ.", "Sau khi chọn thẻ game chạy bình thường (timeScale > 0).")
# ---------------------------------------------------------------- PLAY (E2E per level)
for n in range(1, 11):
    boss = "MiniBoss 1" if n <= 4 else ("MiniBoss 2" if n <= 9 else "Solar Eater")
    spd = "timeScale thật (1.2 do HUDSystem đặt)" if n == 1 else "timeScale 3"
    tc("TC-PLAY-L%02d" % n, ["R14", "R15", "R16", "R19", "R24", "R42"], "Bot chơi chapter 1 level %d (2 lần)" % n, "UC", HIGH,
       "Level %d đã mở; bot không gian lận; %s" % (n, spd), "Boss: %s; giới hạn 12 phút game/lần" % boss,
       "1) Bấm level qua UI. 2) Bot điều khiển joystick (tránh địch, ăn stardust, bám boss). 3) Chọn thẻ Level Up qua UI. 4) Ghi kết quả, lúc boss ra, thời gian đánh boss, cấp Star, HP thấp nhất, số địch hạ, frame time.",
       "Mỗi lần: kết thúc Thắng hoặc Thua (không treo, không exception); boss ra ở phase cuối; ghi đủ chỉ số. Đạt khi ít nhất 1/2 lần thắng.")
tc("TC-PLAY-E2E", ["R11", "R14", "R15", "R16", "R24"], "Chơi chapter 1 từ đầu đến cuối bằng tiến độ thật", "UC", HIGH,
   "Save mới, bot không gian lận", "Level 1→10", "1) Thắng tuần tự level 1..10 bằng UI. 2) Kẹt thì ghi 'kẹt ở level n' và mở khoá bằng save (ghi rõ).",
   "Level n+1 tự mở sau khi thắng level n; hoàn thành chapter 1 không cần mở khoá thủ công.")
# ---------------------------------------------------------------- COMB
tc("TC-COMB-01", ["R20"], "Nhặt Stardust: khối lượng và bộ đếm khớp nhau, mỗi mảnh một lần", "EP", HIGH, "Đang chơi, chưa có nguồn khối lượng khác", "20 giây đầu",
   "1) Bot di chuyển tới stardust gần nhất 20 s. 2) So Δ(CollectStardust), Δ(quest AbsorbStardust), Δ(mass).", "Ba đại lượng bằng nhau (MassGainAmplification = 0): mỗi mảnh đếm đúng một lần.")
tc("TC-COMB-02", ["R21"], "Ngưỡng lên cấp Star – 249/250/251", "BVA", HIGH, "Đang chơi, Star cấp 1", "mass 249, 250, 251",
   "1) Đặt khối lượng (ca hộp trắng) 249 → gọi OnGainExp → đọc LevelStatIndex. 2) Lặp 250, 251.", "249 → cấp 0; 250 → cấp 1; 251 → cấp 1.")
tc("TC-COMB-03", ["R21"], "Ngưỡng lên cấp Star – 2999/3000", "BVA", HIGH, "Đang chơi, Star cấp 4 (mass 1500)", "mass 2999, 3000",
   "1) Đặt khối lượng 2999 rồi 3000, gọi OnGainExp, đọc LevelStatIndex.", "2999 → cấp 3; 3000 → cấp 4 (cấp tối đa).")
tc("TC-COMB-04", ["R22"], "Bảng Level Up: mở, chọn thẻ, tiếp tục", "UC", HIGH, "Đang chơi", "1 lần lên cấp",
   "1) Gây lên cấp bằng mass 250. 2) Chờ bảng PanelLevelUp. 3) Đọc timeScale, số thẻ. 4) Bấm thẻ đầu qua UI. 5) Đọc timeScale, SkillUIItem trong InGamePanel.",
   "Bảng mở với ≥ 1 thẻ và timeScale 0; sau khi chọn: bảng ẩn, timeScale > 0, có biểu tượng kỹ năng trong HUD.")
tc("TC-COMB-05", ["R22"], "Bảng Level Up không có ô trắng Image1", "EG", MID, "Bảng Level Up đang mở", "—",
   "1) Quét Image trong PanelLevelUp: active, enabled, sprite null, alpha > 0.", "Không có Image trắng không sprite đang hiển thị.")
tc("TC-COMB-06", ["R22"], "KT05: thẻ HP tăng MaxHp và HP hiện tại", "WB", HIGH, "Đang chơi", "BuffMaxHP cấp 1",
   "1) Ghi HP hiện tại/tối đa. 2) Áp BuffMaxHP bằng đúng hàm InitBuff mà thẻ gọi. 3) Ghi lại.", "MaxHp tăng; HP hiện tại tăng cùng tỉ lệ; HP không vượt tối đa.")
tc("TC-COMB-07", ["R23"], "Vệ tinh liên kết quỹ đạo (bot thu planet)", "UC", MID, "Trận có Planet/vệ tinh", "—",
   "1) Bot theo Planet tag. 2) Ghi max listSatellites.Count và TotalUnit.", "Số vệ tinh ≤ TotalUnit; vệ tinh quay quanh người chơi. (Ghi 'không kích hoạt' nếu không gặp.)")
tc("TC-COMB-08", ["R23"], "Tàu alien sinh ra và hạ được", "UC", MID, "Đang chơi, stage có Spaceship", "—",
   "1) Chơi 60 s. 2) Ghi quest DestroySpaceship và số alien đã sinh.", "Alien xuất hiện; bộ đếm DestroySpaceship tăng khi hạ.")
tc("TC-COMB-09", ["R18"], "Cảnh báo vùng nguy hiểm Fx_DangerZone", "EG", MID, "Chiến đấu boss", "—",
   "1) Quét GameObject Fx_DangerZone active trong lúc đánh boss.", "Ghi nhận khi nào hiện; không MissingReference.")
tc("TC-COMB-10", ["R15"], "Boss: cutscene và arena", "UC", HIGH, "Boss vừa xuất hiện", "—",
   "1) Khi boss ra, theo dõi camera orthographic size, bossWarning, joystick, arena sau 6 s.", "Camera zoom ra 15 rồi trả lại; bossWarning bật rồi tắt; joystick bị ẩn rồi hiện lại; arena được tạo.")
tc("TC-COMB-11", ["R18"], "Boss dùng kỹ năng, Solar Eater bắn laser", "UC", MID, "Đang đánh boss", "—",
   "1) Theo dõi _state của BaseBoss, SolarLaserBullet active trong 60 s đánh boss.", "Boss chuyển DoAbility ít nhất 1 lần; Solar Eater có laser.")
tc("TC-COMB-12", ["R17"], "Pha nổi giận: HP 51% / 50% / 49%", "BVA", HIGH, "Boss đang sống", "HP hiện tại = 51%, 50%, 49% HP gốc",
   "1) Đặt HP boss (ca hộp trắng). 2) Gọi RandomDelayToNext 30 lần, đo khoảng nghỉ.", "51% → khoảng nghỉ ∈ [5,10]; 50% và 49% → ∈ [2,5] (giảm nửa).")
tc("TC-COMB-13", ["R16"], "Boss HP về 0: biên 1 và 0", "BVA", HIGH, "Boss đang sống", "damage = maxHp-1, maxHp",
   "1) Gây sát thương maxHp-1. 2) Đọc isDead, KillBoss. 3) Gây thêm 1.", "maxHp-1 → boss sống, chưa thắng; về 0 → boss chết, KillBoss=1, game vào Win.")
tc("TC-COMB-14", ["R24"], "Thắng: WinPanel và phần thưởng = mass/10", "BVA", HIGH, "Đang chơi", "mass 9, 10, 11",
   "1) Đặt mass → Win. 2) So tiền trước/sau và số hiển thị.", "Thưởng = ⌊mass/10⌋ cộng đúng một lần; số hiển thị khớp.")
tc("TC-COMB-15", ["R24"], "Thua: LosePanel và phần thưởng = mass/20 đúng một lần", "BVA", HIGH, "Đang chơi", "mass 19, 20, 100",
   "1) Đặt mass → người chơi chết. 2) So tiền trước/sau và số hiển thị.", "Thưởng = ⌊mass/20⌋ cộng một lần; số hiển thị khớp tiền thực nhận.")
tc("TC-COMB-16", ["R25"], "LosePanel: nút Replay/Map hiện và dùng được", "EG", HIGH, "LosePanel hiển thị", "—",
   "1) Chờ 2 s. 2) Đọc localScale và nút; bấm Replay/Map qua EventSystem.", "Nút có localScale ≠ 0, nhìn thấy; bấm được.")
tc("TC-COMB-17", ["R24"], "Hồi sinh sau khi chết", "EG", LOW, "Đang chơi (Normal)", "—",
   "1) Người chơi chết. 2) Ghi lại: có hồi sinh (BasicReSpawn/ReSpawnPlayer) hay GameOver ngay.", "Ghi nhận luồng thực tế (thiết kế hiện tại: GameOver ngay, không hồi sinh).")
# ---------------------------------------------------------------- PAUSE
tc("TC-PAUSE-01", ["R26"], "Pause/Continue 5 lần: gameTimer và timeScale", "ST", HIGH, "Đang chơi (bot sống)", "5 vòng",
   "1) Mỗi vòng: Pause (1 s thực) rồi Continue (1 s thực). 2) Đọc gameTimer, timeScale, state.", "Pause: gameTimer đứng; Continue: gameTimer tăng; timeScale ≥ 1; state InGame.")
tc("TC-PAUSE-02", ["R27"], "Boss vẫn ra đúng giờ sau Pause/Continue", "UC", HIGH, "Level 1, bot sống", "Pause ở ~60 s và ~120 s",
   "1) Chơi, Pause/Continue 2 lần. 2) Đo gameTimer lúc boss xuất hiện.", "Boss ra ở gameTimer ≈ 180 s (±3 s) dù đã Pause.")
tc("TC-PAUSE-03", ["R26"], "Sau Continue GameManager.gameCurrentState phải là InGame", "EG", HIGH, "Đang Pause", "—",
   "1) Pause → Continue. 2) Đọc gameCurrentState; kiểm tra các nơi phụ thuộc state.", "gameCurrentState = InGame (lỗi 'kẹt Pause' của Codex không còn).")
# ---------------------------------------------------------------- UPG
tc("TC-UPG-01", ["R28"], "UpgradePanel có 9 thẻ", "EP", MID, "mapLevelIndices[0]=3", "—",
   "1) Mở UpgradePanel. 2) Đếm UpgradeCard và so với 9 asset UpgradeInfo.", "Đủ 9 thẻ, mỗi thẻ có tiêu đề/giá.")
tc("TC-UPG-02", ["R28"], "Mua nâng cấp: biên tiền price-1 / price / price+1", "BVA", HIGH, "Thẻ Speed Lv1", "tiền = price-1, price, price+1",
   "1) Đặt tiền. 2) Bấm Upgrade trên thẻ Speed. 3) Đọc tiền, speedUpgradeLv.", "price-1: không mua; price: mua, tiền = 0, Lv2; price+1: mua, tiền còn 1.")
tc("TC-UPG-03", ["R28"], "Cả 9 loại thẻ mua được và tăng level", "EP", HIGH, "Tiền dư", "9 loại",
   "1) Với mỗi thẻ bấm Upgrade một lần. 2) So level và tiền.", "Mỗi loại tăng đúng 1 level và trừ đúng giá.")
tc("TC-UPG-04", ["R28"], "Thẻ ở cấp tối đa không mua được", "BVA", MID, "Speed ở cấp tối đa", "level = max",
   "1) Nâng Speed tới tối đa. 2) Bấm Upgrade thêm.", "Không đổi level, không trừ tiền; nút ẩn/không tương tác.")
tc("TC-UPG-05", ["R29"], "Hiệu lực nâng cấp trong trận: Speed và MoreUnit", "EP", HIGH, "Mua Speed Lv2 và MoreUnit Lv2", "—",
   "1) So player.maxSpeed và TotalUnit lúc vào trận giữa save Lv1 và Lv2.", "maxSpeed tăng theo bảng; TotalUnit tăng.")
# ---------------------------------------------------------------- QUEST
tc("TC-QUEST-01", ["R30"], "QuestPanel liệt kê 6 nhiệm vụ + QuestAll", "EP", MID, "Menu", "—",
   "1) Mở QuestPanel. 2) Đếm mục.", "6 nhiệm vụ và 1 nhiệm vụ lớn.")
tc("TC-QUEST-02", ["R30"], "Tiến độ AbsorbStardust tăng khi chơi", "EP", HIGH, "Đang chơi", "—",
   "1) Chơi 20 s. 2) Đọc quest AbsorbStardust trước/sau.", "Bộ đếm tăng bằng số mảnh nhặt.")
tc("TC-QUEST-03", ["R30"], "Bảng quyết định nhận thưởng (xong/chưa × đã nhận/chưa)", "DT", HIGH, "Quest AbsorbStardust", "4 tổ hợp",
   "1) Đặt tiến độ và cờ đã nhận theo từng tổ hợp. 2) Mở QuestPanel. 3) Bấm Claim (qua EventSystem). 4) So tiền.",
   "Chỉ (xong, chưa nhận) nhận được 1000; 3 tổ hợp còn lại không đổi tiền.")
tc("TC-QUEST-04", ["R30"], "Không nhận được hai lần (KT08)", "EG", HIGH, "Quest đã xong", "—",
   "1) Claim. 2) Claim lại. 3) Thoát, nạp lại, Claim lần nữa.", "Tiền chỉ tăng một lần; trạng thái Claimed giữ sau khi nạp lại.")
tc("TC-QUEST-05", ["R31"], "Sang ngày mới: nhiệm vụ ngày đặt lại", "BVA", MID, "loginDay = hôm qua", "Hôm qua / hôm nay",
   "1) Đặt tiến độ, loginDay = hôm qua. 2) Nạp lại. 3) Đọc tiến độ, cờ đã nhận.", "Nhiệm vụ ngày về 0 và có thể nhận lại; ghi nhận hành vi thực tế.")
tc("TC-QUEST-06", ["R30"], "QuestAll chỉ nhận sau 6 nhiệm vụ", "BVA", MID, "—", "5 và 6 nhiệm vụ đã nhận",
   "1) Nhận 5 nhiệm vụ → QuestAll. 2) Nhận thêm 1 → QuestAll.", "5: không nhận được QuestAll; 6: nhận 6000.")
# ---------------------------------------------------------------- ACH
tc("TC-ACH-01", ["R32"], "AchivementPanel liệt kê đủ thành tựu", "EP", MID, "Menu", "—",
   "1) Mở AchivementPanel. 2) Đếm mục hiển thị.", "Hiển thị đủ 8 thành tựu, không MissingReference.")
tc("TC-ACH-02", ["R32"], "Cập nhật tiến độ thành tựu", "EP", LOW, "Menu", "Supremacy +1",
   "1) AchivementManager.UpdateProgress. 2) Đọc progress.", "Tiến độ tăng; isDone chuyển true khi đủ.")
# ---------------------------------------------------------------- SET
tc("TC-SET-01", ["R33"], "Bật/tắt nhạc và nhớ sau khi nạp lại", "EP", HIGH, "SettingPanel mở", "Music on→off→on",
   "1) Bấm nút Music. 2) Đọc MusicEnabled, mixer 'Music'. 3) Nạp lại scene, đọc lại.", "Tắt: mixer -80 dB và PlayerPrefs musicOn=0; giữ nguyên sau nạp lại.")
tc("TC-SET-02", ["R33"], "Bật/tắt SFX và nhớ sau khi nạp lại", "EP", HIGH, "SettingPanel mở", "Sfx on→off→on",
   "1) Bấm nút SFX. 2) Gọi PlaySFX khi tắt. 3) Nạp lại.", "Tắt: PlaySFX không phát; mixer -80 dB; giữ sau nạp lại.")
tc("TC-SET-03", ["R34"], "Đổi ngôn ngữ EN ↔ ES và nhớ sau khi nạp lại", "EP+BVA", MID, "SettingPanel mở", "LanguageCount 1,2",
   "1) Bấm nút Spanish. 2) Đọc SelectedLocale, save.LanguageCount. 3) Nạp lại.", "Locale đổi và LanguageCount lưu 2; giữ sau nạp lại; quay lại English được.")
tc("TC-SET-04", ["R33", "R34"], "Chỉ số ngôn ngữ ngoài danh sách Locale", "BVA", LOW, "save.LanguageCount = 3", "LanguageCount = 0 và 3 (biên danh sách)",
   "1) Đặt LanguageCount rồi nạp Main/SettingPanel.", "Không exception, dùng Locale hợp lệ. (Ghi nhận nếu IndexOutOfRange.)")
# ---------------------------------------------------------------- SAVE
tc("TC-SAVE-01", ["R35"], "Tiến độ level và chapter được lưu qua lần mở lại", "UC", HIGH, "Thắng level 1", "—",
   "1) Thắng level 1 (mở level 2). 2) Nạp lại scene (tải từ đĩa). 3) Đọc mapLevelIndices, mở MapPanel.", "Level 2 vẫn mở sau khi nạp lại.")
tc("TC-SAVE-02", ["R35"], "Tiền và nâng cấp được lưu", "UC", HIGH, "Tiền = 777, Speed Lv3", "—",
   "1) Đặt tiền và nâng cấp qua UI. 2) Nạp lại. 3) Đọc.", "Giá trị còn nguyên.")
tc("TC-SAVE-03", ["R35"], "Nhiệm vụ được lưu", "UC", MID, "Tiến độ quest = 7; 1 quest đã nhận", "—",
   "1) Nạp lại. 2) Đọc questSavedData.", "Tiến độ và danh sách đã nhận còn nguyên.")
tc("TC-SAVE-04", ["R35"], "File save hỏng không làm crash", "EG", HIGH, "File data.ss bị ghi rác", "10 byte rác",
   "1) Ghi rác vào data.ss. 2) Nạp Main.", "Game vào Menu với save mới, không crash/exception không bắt được.")
tc("TC-SAVE-05", ["R35"], "File save thiếu: tạo mới", "EP", MID, "Không có data.ss", "—",
   "1) Xoá data.ss. 2) Nạp Main.", "Tạo save mặc định (xem TC-BOOT-02).")
tc("TC-SAVE-06", ["R36"], "Thoát giữa trận không hỏng save / không mở khoá", "ST", HIGH, "Đang chơi level 1 (mở level 1)", "—",
   "1) Vào level 1. 2) Chơi 10 s. 3) Rời trận (nạp lại scene như thoát app). 4) Đọc save.", "mapLevelIndices không đổi; tiền không đổi; save đọc được.")
# ---------------------------------------------------------------- AUDIO
tc("TC-AUDIO-01", ["R37"], "Nhạc menu phát", "EP", MID, "Menu", "—",
   "1) Đọc musicSource.isPlaying và clip.", "Đang phát clip Main Menu BG1/BG2.")
tc("TC-AUDIO-02", ["R37"], "Nhạc trong trận phát", "EP", MID, "Đang chơi", "—",
   "1) Vào level 1. 2) Đọc musicSource.", "Đang phát clip Ingame BG1/BG2.")
tc("TC-AUDIO-03", ["R37"], "Nhạc boss phát khi boss xuất hiện", "EP", MID, "Đang đánh boss", "—",
   "1) Khi boss active, đọc musicSource.clip.", "Clip = EntityBattle.")
tc("TC-AUDIO-04", ["R37"], "SFX bắn, trúng, nổ, thắng, thua có phát", "EP", HIGH, "Chơi tới Win và Lose", "—",
   "1) Mỗi frame đọc các AudioSource SFX đang phát. 2) Tập hợp tên clip.", "Có Pistol/Laser (bắn), Hit, Destroy, Victory (thắng), Defeat (thua).")
tc("TC-AUDIO-05", ["R37"], "Mọi hằng số âm thanh có clip", "EP", MID, "—", "Tags.* âm thanh",
   "1) Duyệt hằng Tags; tra trong AudioManager.musicSound/sfxSound.", "Không có tên nào thiếu clip (liệt kê những tên im lặng nếu có).")
# ---------------------------------------------------------------- DISP
tc("TC-DISP-01", ["R38"], "Chữ TMP đều có font hợp lệ", "SMK", HIGH, "Scene Main", "Tất cả TMP_Text kể cả đang tắt",
   "1) Quét TMP_Text trong scene. 2) Đếm font null/thiếu/mặc định (LiberationSans).", "Không có font null; không có chữ rơi về LiberationSans do font thiếu.")
tc("TC-DISP-02", ["R38"], "Không có ô trắng (Image không sprite) ở các màn hình chính", "EG", HIGH, "Các panel mở lần lượt", "Open, Map, Quest, Achievement, Upgrade, Setting, InGame, Win, Lose",
   "1) Mở từng panel. 2) Quét Image active có sprite null và alpha > 0 (loại trừ Image đóng vai trò nền/mask).", "Danh sách Image không sprite; mỗi cái phải là nền cố ý.")
tc("TC-DISP-03", ["R38"], "Không có material hồng (shader lỗi)", "EG", HIGH, "Trong trận có boss", "—",
   "1) Quét Renderer active: shader không hỗ trợ / InternalErrorShader.", "Không có Renderer hồng.")
tc("TC-DISP-04", ["R38"], "Đối chiếu MissingArt_Report: sprite người chơi và boss", "EG", MID, "Menu và trận", "—",
   "1) Đọc SetImagePlayer.playerImages, sprite các cấp Star, sprite boss. 2) Chụp ảnh.", "Không có sprite null cho các thực thể đang dùng.")
tc("TC-DISP-05", ["R38"], "Chụp ảnh từng màn hình để xem bằng mắt", "SMK", MID, "—", "Mọi panel",
   "1) Chụp màn hình từng panel và cảnh trận/boss.", "Ảnh được lưu; đánh giá thủ công bố cục/chữ/ảnh.", MANUAL)
# ---------------------------------------------------------------- REL
tc("TC-REL-01", ["R39"], "Nút/bảng Cheat có lộ ra người chơi không", "EG", HIGH, "Menu, UpgradePanel, trận", "—",
   "1) Quét GameObject active có CheatUI/CheatEntity/GodSpawn hoặc tên chứa 'cheat'. 2) Kiểm tra nút cheat trong UpgradePanel.", "Không có nút/bảng Cheat hiển thị trong bản phát hành.")
tc("TC-REL-02", ["R40"], "Firebase/Facebook/Analytics không gây lỗi khi khởi động", "NF", MID, "Máy dev có mạng; không ép được offline", "—",
   "1) Chạy 30 s, đọc log tìm exception/cảnh báo Firebase, Facebook. 2) Rà code khởi tạo.", "Không exception không bắt; không treo. (Không mô phỏng được 'không mạng' bằng script — xem giới hạn.)", "Tự động + thủ công")
# ---------------------------------------------------------------- BUILD
tc("TC-BUILD-01", ["R41"], "Build Windows64 biên dịch được", "SMK", HIGH, "Unity CLI, thư mục ngoài repo", "-buildWindows64Player",
   "1) Chạy Unity batchmode build.", "Build thành công, có file .exe.")
tc("TC-BUILD-02", ["R41"], "Chạy bản build 2 phút không crash", "SMK", HIGH, "Có .exe", "-logFile",
   "1) Chạy .exe 120 s. 2) Đọc log.", "Không crash; log không có exception ở menu.")
# ---------------------------------------------------------------- PERF
tc("TC-PERF-01", ["R42"], "Thời gian frame ở menu", "NF", LOW, "Menu 10 s", "—", "1) Đo deltaTime 600 frame.", "Trung bình ≤ 33 ms.")
tc("TC-PERF-02", ["R42"], "Thời gian frame trong trận (từ các lần bot chơi)", "NF", HIGH, "Bot chơi level 1..10", "—",
   "1) Đo unscaledDeltaTime trung bình và tệ nhất mỗi lần chơi.", "Trung bình ≤ 33 ms; tệ nhất < 200 ms (loại trừ khung nạp scene).")
# ---------------------------------------------------------------- REG
tc("TC-REG-A", ["R43", "R15"], "Hồi quy A: boss xuất hiện ở các level", "REG", HIGH, "Chạy từ TC-PLAY", "level 1..10",
   "1) Lấy thời điểm boss từ các lần bot chơi.", "Boss xuất hiện ở mọi level đã chơi, không exception.")
tc("TC-REG-B", ["R43"], "Hồi quy B: pool boss thiếu → SpawnUnit tự dựng lại", "REG+WB", HIGH, "Đang chơi level 1", "Xoá pool Boss",
   "1) Xoá pool Boss khỏi ObjectPool. 2) Gọi SpawnUnit(Boss) (private, phản chiếu). 3) Đọc log và BaseBoss.", "Có log lỗi rõ ràng; boss vẫn được tạo; không NullReferenceException.")
tc("TC-REG-C", ["R43", "R14"], "Hồi quy C: phase boss ở 150–180 s (dữ liệu + đo thực)", "REG+BVA", HIGH, "—", "timeToTrigger phase cuối của DataStage-1..10; mốc 179/180/181 s",
   "1) Đọc dữ liệu stage. 2) Chạy 1 trận: tại gameTimer 179, 180, 181 ghi currentStageIndex và boss.", "Phase cuối ∈ [150,180]; ở 179 s chưa boss; ≥ mốc có boss.")
tc("TC-REG-D", ["R43", "R17", "R21"], "Hồi quy D: bảng chỉ số Star, ngưỡng mass, HP boss", "REG", HIGH, "—", "5 cấp Star; 3 MiniBoss; 4 boss cuối",
   "1) Đọc CharacterInfo.statLevels của Star: bulletDamage, bulletRate, massRequired. 2) Đọc baseHp boss.",
   "Damage 10/14/20/28/40; bulletRate 1/0.909/0.8/0.714/0.625; mass 0/250/750/1500/3000; boss HP 600/800/1000, boss cuối 1500, DeathStar 600.")
tc("TC-REG-E", ["R43", "R09"], "Hồi quy E: đủ 10 bộ stage, mỗi bộ có Boss phase cuối", "REG", HIGH, "—", "DataStage-1..10; listMaps",
   "1) StageSystem.listMaps.Count. 2) Mỗi bộ: số phase, maxNumber Boss =1, điều kiện KillBoss.", "listMaps = 10 phần tử đúng thứ tự; mọi bộ có phase boss cuối với KillBoss > 0.")
tc("TC-REG-F", ["R43", "R38"], "Hồi quy F: không còn dấu xung đột .meta; font TMP gán lại", "REG", MID, "—", "Assets/**/*.meta",
   "1) Quét '<<<<<<<' trong .meta. 2) Kiểm tra Fx_DangerZone nạp được. 3) Xem TC-DISP-01.", "Không còn .meta xung đột; font hợp lệ.")
