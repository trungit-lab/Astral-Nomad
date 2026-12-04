"""Build Reports/ClientTest_Report.md from results + bot runs. Run: python -I build_report.py (after merge_results.py)."""
import glob, json, os, re
from collections import Counter

HERE = os.path.dirname(os.path.abspath(__file__))
CT = os.path.join(HERE, '..')
R = os.path.join(CT, 'results')
OUT = os.path.join(CT, '..', 'ClientTest_Report.md')


def J(p):
    return json.load(open(p, encoding='utf-8'))


res = J(os.path.join(R, 'results.json'))
cnt = Counter(v['status'] for v in res.values())
total = len(res)


def runs(d):
    out = {}
    for f in glob.glob(os.path.join(d, 'play_L*_a*.json')):
        m = re.search(r'play_L(\d+)_a(\d+)', f)
        out[(int(m.group(1)), int(m.group(2)))] = J(f)
    return out


v2 = runs(R)
v1 = runs(os.path.join(CT, 'history', 'bot_v1'))
boss2 = {int(re.search(r'boss_L(\d+)', f).group(1)): J(f) for f in glob.glob(os.path.join(R, 'boss_L*.json'))}
boss1 = {int(re.search(r'boss_L(\d+)', f).group(1)): J(f) for f in glob.glob(os.path.join(CT, 'history', 'bot_v1', 'boss_L*.json'))}


def fmt_run(r):
    boss = ('%.0f s' % r['bossAt']) if r['bossAt'] >= 0 else '—'
    return '%s; boss %s; Star %d; HP min %.0f%%; hạ %d; exc %d' % (r['outcome'], boss, r['maxStarLevel'], r['minHpPct'], r['kills'], r['exceptions'])


L = []
w = L.append
w('# Báo cáo kiểm thử client — Astral Nomad (chapter 1)\n')
w('Ngày chạy: 2026-12-05. Nhánh `claude/client-test-2bc71a` (đã merge `claude/workspace` tới commit `41c2777d`). Unity 6000.3.9f1, chạy PlayMode bằng dòng lệnh trong cửa sổ Editor thật (không `-nographics`), Windows 11. Người thực hiện: Claude (kiểm thử viên tự động) theo `Reports/ClientTest/Brief.md`. **Chỉ kiểm thử và báo cáo, không sửa game.**\n')
w('## 1. Tóm tắt\n')
w('- **%d test case** đã chạy: **%d Đạt, %d Không đạt, %d Bị chặn, %d Không test được** (%.0f%% đạt). Tài liệu: `TestPlan.md`, `Requirements.md`, `TestCases.md`/`.csv`, `Traceability.md` trong `Reports/ClientTest/`.' % (total, cnt['Đạt'], cnt['Không đạt'], cnt['Bị chặn'], cnt['Không test được'], 100.0 * cnt['Đạt'] / total))
w('- Có **%d lỗi game (BUG-01…BUG-%02d)** và 3 phát hiện về cân bằng/độ khó (F-01…F-03). Nghiêm trọng nhất: **không build được bản player** (BUG-01), **game không có nhạc nào** vì 5 mục âm thanh nền không gán clip (BUG-02), **thưởng khi thua cộng gấp đôi số hiển thị** (BUG-04), **Pause→Continue kẹt trạng thái Pause** (BUG-03).' % (13, 13))
w('- Các sửa A–F của phiên sửa **đều giữ được trong chơi thật**: boss ra đúng 180 s (level 1–9) và 150 s (level 10), `listMaps` = 10, DataStage-1..10 nạp đúng, 5 mục cân bằng Star/boss đúng bảng, pha nổi giận kích hoạt (boss L1 xuống dưới 50% máu lúc 55,7 s sau khi vào phase boss), không còn NullReference ở `SpawnUnit`.')
w('- **Chơi thật bằng bot (21 lần, 10 level):** bot v2 thắng level 1–9 (16/18 lần) nhưng **thua cả 2 lần ở level 10 (Solar Eater)**; chưa lần nào đi hết chapter 1. Chi tiết mục 4.')
w('- Chưa test được: thiết bị cảm ứng thật (KT02), build/chạy Windows (build hỏng), tutorial đầy đủ (bot chưa làm được), thị giác của một số màn (cần xem tay), các sự kiện phụ thuộc mạng.\n')
w('> **Giới hạn quan trọng:** bot là một chương trình đơn giản (né địch, ăn Stardust, bám boss, chọn thẻ đầu tiên, bấm Consume khi máu < 55%). Kết quả thắng/thua phản ánh *độ khó với bot này*, không phải với người chơi thật. Đề nghị người chơi thật chơi thử level 1, 5 và 10 trước khi kết luận về cân bằng.\n')

w('## 2. Phạm vi, môi trường, cách làm\n')
w('- Công cụ: `[UnityTest]` (NUnit) chạy trong Unity; bot điều khiển **joystick qua `PointerEventData`** và bấm mọi nút qua **`EventSystem`/`onClick`** (nút không `interactable` không bấm được). Không dùng chế độ bất tử, không `CheatEntity`/`GodSpawn`, không sửa chỉ số/dữ liệu/ScriptableObject lúc chạy, không dịch chuyển.')
w('- **Tốc độ:** level 1 chạy ở tốc độ gốc của game (HUDSystem đặt 1,2×); **level 2–10 chạy `Time.timeScale = 3`** để rút ngắn thời gian. Giới hạn 12 phút game/lần (không lần nào chạm giới hạn). Hai lần chạy chính thức mỗi level.')
w('- **Mở khoá level bằng save:** mỗi lần chạy bắt đầu từ save mới với level đó đã mở sẵn (không tích luỹ nâng cấp), vì vậy **không có lần nào đi tuần tự từ level 1**; điều này được nêu rõ ở TC-PLAY-E2E. Chạy ở Editor, nên số khung hình không đại diện cho điện thoại.')
w('- **Ca can thiệp trạng thái (đánh dấu rõ):** TC-COMB-12/13 (đặt HP boss, hộp trắng), TC-COMB-02..04 (đặt khối lượng để kiểm tra ngưỡng), và **"kịch bản boss tách riêng – có can thiệp trạng thái"** (mục 5): vào level 1/5/10 rồi gọi `StageSystem.SetStageIndex(<phase boss>)` (cùng lời gọi `NextStage` dùng), người chơi giữ nguyên cấp 1, không bất tử, không sửa data.')
w('- Save của người dùng (`data.ss`) đã được sao lưu và sẽ được khôi phục; registry `HKCU\\Software\\SVPlanetOracleIsolation\\CB-A01-20261010` không tồn tại trước khi test nên không có gì để sao lưu. Sai lệch so với plan: nhánh test dùng `merge` (không `--ff-only`) để lấy commit cuối của phiên sửa theo yêu cầu của phiên điều phối.\n')

w('## 3. Kết quả theo nhóm\n')
w('Bảng tổng hợp theo nhóm nằm ở đầu `TestCases.md`; truy vết yêu cầu ở `Traceability.md`.\n')
groups = {}
for k, v in res.items():
    g = k.split('-')[1]
    groups.setdefault(g, Counter())[v['status']] += 1
w('| Nhóm | Đạt | Không đạt | Bị chặn | Không test được |\n|---|---:|---:|---:|---:|')
for g, c in groups.items():
    w('| %s | %d | %d | %d | %d |' % (g, c['Đạt'], c['Không đạt'], c['Bị chặn'], c['Không test được']))
w('')

w('### 3.1 Lịch sử chạy (minh bạch)\n')
hist = []
for name, label in [('run2_results', 'Lần 2 — sau khi sửa lỗi bộ test #1 (tìm OpenPanel)'), ('run3_results', 'Lần 3 — sau khi chạy lại COMB/UPG/DISP/AUDIO/STATE'), ('run4_results', 'Lần 4 — bot v2 + bộ dò ô trắng tinh chỉnh')]:
    d = os.path.join(CT, 'history', name)
    rows = [J(f) for f in glob.glob(os.path.join(d, 'TC-*.json'))]
    c = Counter(r['status'] for r in rows)
    hist.append((label, len(rows), c))
w('| Lần chạy | Số ca | Đạt | Không đạt | Bị chặn | Không test được |\n|---|---:|---:|---:|---:|---:|')
w('| Lần 1 — bộ test chưa tìm được `OpenPanel` (lỗi của bộ test) | 96 | 18 | 62 | 10 | 6 |')
for label, n, c in hist:
    w('| %s | %d | %d | %d | %d | %d |' % (label, n, c['Đạt'], c['Không đạt'], c['Bị chặn'], c['Không test được']))
w('| **Cuối cùng (gộp 96 ca tự động + 13 ca suy ra từ bot/build)** | %d | %d | %d | %d | %d |\n' % (total, cnt['Đạt'], cnt['Không đạt'], cnt['Bị chặn'], cnt['Không test được']))
w('Số liệu từng ca của lần 1 không còn (đã xoá để chạy lại); các lần 2–4 nằm ở `Reports/ClientTest/history/`. **Lỗi của bộ test (đã sửa, không tính là lỗi game)** được liệt kê ở cuối `TestCases.md` ("Thay đổi của bộ test"): không tìm thấy `OpenPanel` đặt sẵn trong scene; chụp ảnh bằng `WaitForEndOfFrame` làm treo ở batchmode; kỳ vọng sai cấp nâng cấp tối đa (Lv6, không phải Lv5); bộ đếm stage bị đặt lại khi sang phase; Consume làm sai tiền điều kiện của COMB-01; bộ dò ô trắng báo nhầm `Cloud`.\n')

w('## 4. Chơi chapter 1 bằng bot\n')
w('### 4.1 Bot v2 (kết quả chính thức — bấm Consume khi máu < 55%)\n')
w('| Level | Boss | Tốc độ | Lần 1 | Lần 2 | Kết luận |\n|---:|---|---|---|---|---|')
for n in range(1, 11):
    boss = 'MiniBoss 1' if n <= 4 else ('MiniBoss 2' if n <= 9 else 'Solar Eater')
    a = [v2[(n, k)] for k in (1, 2)]
    wins = sum(1 for r in a if r['outcome'] == 'Thắng')
    w('| %d | %s | %s | %s | %s | thắng %d/2 |' % (n, boss, 'gốc ×1,2' if n == 1 else '×3', fmt_run(a[0]), fmt_run(a[1]), wins))
w('')
w('Cột `exc` là số `MissingReferenceException` thu được trong lần chạy (BUG-05). Lần chạy L1 lần 1 thua ở giây 17 trước khi bot dùng Consume (`consumePresses = 0`); đây là điểm yếu của bot, không phải bằng chứng về game.\n')
a3 = v1.get((1, 3))
w('### 4.2 Bot v1 (lịch sử — không bấm Consume) và lần bổ sung "lần 3 – có đo nguồn sát thương"\n')
w('Bot v1 **thua 21/21 lần** trong 11–98 giây (cấp Star 1–2), (giây sống ghi bên dưới; không đối chiếu từng lần có tới boss hay không): ' + ', '.join('L%d/%d %.0f s' % (k[0], k[1], r['gameSeconds']) for k, r in sorted(v1.items()) if k[1] in (1, 2)) + '. Kết quả giữ nguyên ở `history/bot_v1/`.\n')
if a3:
    w('**L1 lần 3 – có đo nguồn sát thương (bot v1, tốc độ gốc):** %s, %.0f s. Sát thương nhận (gán theo nguồn gần nhất khi máu giảm, mang tính tham khảo): `%s`. Số địch còn sống mỗi 10 s: `%s`.\n' % (a3['outcome'], a3['gameSeconds'], a3.get('damageBy', ''), a3.get('aliveSnaps', '')))
w('Gộp nguồn sát thương của các lần bot v1 có đo (L2–L10): **tiếp xúc EnemyChaser** và **hao máu định kỳ do vệ tinh** (`Player.UpdateSatelliteHealthLoss`, mỗi 2 s trừ tổng (cấp+1) các vệ tinh đang giữ — người chơi mới có 2 vệ tinh, tức ≈1 HP/s trên 100 HP) là hai nguồn lớn nhất; Shooter đóng góp ít trong phút đầu. Con số "gần nhất" có thể gán nhầm cho vùng scene `DestroyAlienFar` (một collider lớn không có script).\n')
w('### 4.3 Chỉ số theo level (bot v2, 2 lần/level)\n')
w('| Level | Thắng | Thời điểm boss (s) | Thời gian đánh boss (s, lần thắng) | Cấp Star max | Địch hạ TB | HP thấp nhất TB | Level-up TB | Frame TB (ms) | Exception |\n|---:|---:|---|---|---:|---:|---:|---:|---:|---:|')
for n in range(1, 11):
    a = [v2[(n, k)] for k in (1, 2)]
    bs = ', '.join('%.1f' % r['bossAt'] if r['bossAt'] >= 0 else '—' for r in a)
    fs = ', '.join('%.0f' % r['bossFightSeconds'] for r in a if r['outcome'] == 'Thắng' and r['bossFightSeconds'] > 0) or ('(gameSeconds ghi 0 do đồng hồ reset, không đo)' if any(r['outcome'] == 'Thắng' for r in a) else '—')
    w('| %d | %d/2 | %s | %s | %d | %.0f | %.0f%% | %.1f | %.1f | %d |' % (n, sum(1 for r in a if r['outcome'] == 'Thắng'), bs, fs, max(r['maxStarLevel'] for r in a), sum(r['kills'] for r in a) / 2.0, sum(r['minHpPct'] for r in a) / 2.0, sum(r['levelUps'] for r in a) / 2.0, sum(r['avgFrameMs'] for r in a) / 2.0, sum(r['exceptions'] for r in a)))
w('\nGhi chú: hai lần chạy chính thức của level 1 (lần 2) và level 2 (lần 1) được chạy trước khi sửa cách ghi `gameSeconds` nên thời gian đánh boss của hai lần thắng đó **không đo được** (không ước lượng). Từ level 3 trở đi thời gian đánh boss lấy từ `gameSeconds − bossAt`.\n')
w('### 4.4 Nhận xét nhịp chơi và độ khó\n')
w('- **Nhịp:** boss ra đúng mốc (180 s; level 10: 150 s). Bot v2 sống tới mốc boss ở 19/20 lần chạy level 1–10 (trừ L1 lần 1); thời gian đánh boss ở các lần thắng đo được là 12–95 s game (bảng 4.3). Mốc boss khớp mục tiêu "gặp boss trong 3 phút" của bước C.')
w('- **F-01 (độ khó level 10):** người chơi cấp Star 3 thua Solar Eater (1500 HP, laser) cả 2 lần (boss còn nhiều máu). Trong kịch bản boss tách riêng, người chơi cấp 1 chỉ trụ 12 s và làm boss mất 2% máu. Cần người chơi thật xác nhận có chơi được không.')
w('- **F-02 (phút đầu ở cấp 1):** bot v1 thua trong khoảng 1 phút ở mọi level; hao máu vệ tinh định kỳ + Chaser (xuất hiện từ ~40 s) làm người chơi mới không dùng Consume sẽ chết sớm. Nút Consume là cơ chế sống còn nhưng chỉ có hướng dẫn trong tutorial.')
w('- **F-03 (khối lượng phần thưởng):** thưởng khi thắng = mass/10 và khi thua hiển thị mass/20 (cộng thực tế gấp đôi, xem BUG-04). Khối lượng tối đa 3000 → tối đa 300 Dark Matter/ván thắng; giá nâng cấp đầu tiên của Speed là 100.\n')

w('## 5. Kịch bản boss tách riêng – có can thiệp trạng thái\n')
w('Vào level 1, 5, 10, đợi 1 s rồi gọi `StageSystem.SetStageIndex(<chỉ số phase cuối>)`. Người chơi cấp 1 (không bất tử, không sửa data). Bot v2 đánh boss bình thường.\n')
w('| Level | Boss (HP gốc) | Kết quả bot v2 | Trụ được (s) | Máu boss thấp nhất | Nổi giận (≤50% HP) | Cutscene/Arena | Kỹ năng/laser | Nguồn sát thương (gần nhất) |\n|---:|---|---|---:|---:|---|---|---|---|')
for n in (1, 5, 10):
    r = boss2[n]
    m = re.search(r'boss=(\S+) baseHp=(\S+) bossHpMinPct=(\S+) enrageAt=(\S+) survivedAfterBoss=(\S+)', r['notes'])
    name, hp, mn, en, sv = m.groups()
    w('| %d | %s (%s) | %s | %s | %s%% | %s | zoom %.0f, warning %s, arena %s | %d lần DoAbility, laser %d lần quét | %s |' % (n, name.replace('(Clone)', ''), hp, r['outcome'], sv, mn.replace(',', '.'), ('có, ở %s s' % en.replace(',', '.')) if float(en.replace(',', '.')) >= 0 else 'chưa', r['cutsceneMaxOrtho'], 'bật' if r['bossWarningSeen'] else 'không', 'tạo' if r['arenaSeen'] else 'chưa tạo', r['bossAbilityStarts'], r['laserFrames'], r.get('damageBy', '')))
w('')
w('Kết quả lần đầu của kịch bản này (bot v1, không Consume): thua sau 50 s / 32 s / 13 s, boss còn 57,6% / 88,6% / 97,7% máu (`history/bot_v1/boss_L*.json`).\n')
w('Kết luận: cutscene (camera zoom ra 22), bảng cảnh báo boss, arena (khi người chơi trụ đủ lâu), chuyển trạng thái kỹ năng, laser của Solar Eater và pha nổi giận (boss L1 xuống ≤50% HP lúc 55,7 s) đều hoạt động. Không có exception nào trong code boss/StageSystem/ObjectPool. Nhạc boss không phát (BUG-02).\n')

w('## 6. Danh sách lỗi\n')
w('Mức độ: **Chặn** (không ship được) / **Cao** / **Trung bình** / **Thấp**. Tần suất: số lần gặp / số lần thử.\n')
bugs = [
    ('BUG-01', 'Chặn', 'Không build được bản player Windows (và mọi nền tảng)', 'Mở project bằng Unity 6000.3.9f1; chạy `-batchmode -executeMethod ClientBuild.Windows` (BuildPipeline.BuildPlayer, scene trong EditorBuildSettings).', 'Build thất bại: CS0234 `using UnityEditor.U2D.Aseprite;` ở `Assets/Script/GameManager.cs:5` và `Assets/Script/UI/LosePanel.cs:6` (namespace chỉ có trong Editor). 1/1.', 'TC-BUILD-01, TC-BUILD-02', 'logs/build_windows.log'),
    ('BUG-02', 'Cao', 'Game không có nhạc nền nào (menu, trong trận, boss)', 'Vào game, mở menu hoặc bắt đầu level; đọc `AudioManager.musicSource`.', '`AudioManager.musicSound` có đủ 5 mục (MainBG1, MainBG2, IngameBG1, IngameBG2, EntityBattle) nhưng **cả 5 không gán clip** → `PlayAlternatingMusic` return sớm. `musicSource.isPlaying = false`, `clip = null`. SFX thì có (18 mục, đủ bắn/trúng/nổ/thắng/thua). 4/4 lần.', 'TC-AUDIO-01, 02, 03, 05', 'logs/unity-playmode.log'),
    ('BUG-03', 'Trung bình', 'Pause → Continue không trả `gameCurrentState` về `InGame` (kẹt `Pause`)', 'Trong trận bấm Setting (Pause), bấm Continue; đọc `GameManager.gameCurrentState`.', 'Đồng hồ stage dừng/chạy đúng, người chơi điều khiển được, nhưng `gameCurrentState` vẫn là `Pause` sau Continue (5/5 vòng Pause/Continue ở PAUSE-01; 3/3 ca STATE-03, PAUSE-01, PAUSE-03). Trong 21 lần bot chơi (có 2 lần Pause ở PAUSE-02) game vẫn thắng/thua được, nhưng mọi logic phụ thuộc trạng thái có thể sai.', 'TC-STATE-03, TC-PAUSE-01, TC-PAUSE-03', 'logs/unity-playmode.log'),
    ('BUG-04', 'Trung bình', 'Thua: tiền thưởng cộng thực tế gấp đôi số hiển thị', 'Chơi tới khi chết với khối lượng 20 hoặc 100; so `ownedDarkMatter` trước/sau với số trên LosePanel.', 'Mass 20: cộng 2, hiển thị 1; mass 100: cộng 10, hiển thị 5 (mass/20 hiển thị, mass/10 cộng). Thắng thì đúng 1:1. Gợi ý nguyên nhân: `LosePanel.CalculateFinalReward` cộng `finalDisplayReward` (dòng gán đang bị comment). 3/3.', 'TC-COMB-14 (đạt), TC-COMB-15', 'logs/unity-playmode.log'),
    ('BUG-05', 'Trung bình', '`MissingReferenceException` lặp lại khi chơi: `EnemyShooter` đã huỷ nhưng vẫn bị truy cập', 'Chơi bất kỳ level có Shooter, hạ một Shooter khi còn địch khác.', 'Stack: `BaseEnemy.ApplySeparation` → `TryGetSeparationBody` (`BaseEnemy.cs:144`) → `Behaviour.get_isActiveAndEnabled`. 59 lần trong 21 lần bot chơi (hầu hết lần chạy có 1–10). Game không crash, nhưng một phần logic tách địch bị bỏ. Ngoài ra thấy `MissingReferenceException` của `UnityEngine.UI.Image` ở QUEST-03 và PAUSE-03.', 'TC-PLAY-Lxx, TC-COMB-01, TC-REG-C', 'logs/v2_play_5_1.log'),
    ('BUG-06', 'Trung bình', 'Nút Thành tựu (Achievement) ẩn ở menu, không vào được màn Thành tựu', 'Mở menu chính; nút `achieBtn` không hiện (menu chỉ có Quest, Play, Upgrade).', 'Không thể mở `AchivementPanel` qua UI nên TC-ACH-01/MENU-04 không đạt (có thể là cố ý ẩn; cần chủ dự án xác nhận). 3/3.', 'TC-MENU-01, TC-MENU-04, TC-ACH-01', 'Reports/ClientTest/TC-BOOT-01/menu.png'),
    ('BUG-07', 'Trung bình', 'Nhiệm vụ ngày: sang ngày mới tiến độ về 0 nhưng cờ "đã nhận" không bị xoá', 'Đặt ngày đăng nhập là hôm qua với quest đã nhận, mở QuestPanel.', 'Sau sang ngày mới: AbsorbStardust = 0 nhưng `lstClaimedQuestIds` vẫn chứa quest; nút nhận không tương tác → nhiệm vụ ngày không nhận lại được ở ngày kế tiếp. 3/3.', 'TC-QUEST-05', 'logs/unity-playmode.log'),
    ('BUG-08', 'Trung bình', 'Nút Next sau khi thắng ném `NullReferenceException` ở `StageSystem.StartGame` (không ổn định)', 'Thắng level 1, bấm Next (`nextchaterBtn`).', '`StageSystem.cs:227` (`_tutorialStageSystem` null khi scene nạp lại) → về Menu thay vì vào level 2. Gặp ở lần chạy 2 và 3, không gặp ở lần 4: **2/3 lần**. Có thể do thứ tự `Start()` giữa `GameManager` và `StageSystem`.', 'TC-STATE-09', 'history/run2_results, history/run3_results'),
    ('BUG-09', 'Thấp', 'Mở Setting với `LanguageCount` ngoài miền (3) ném `ArgumentOutOfRangeException`', 'Ghi save có `LanguageCount = 3` (chỉ có 3 locale, chỉ số hợp lệ 0..1 theo mã), mở Setting.', 'Exception khi mở panel; panel vẫn mở. Chỉ xảy ra khi save bị sửa/hỏng. 1/1.', 'TC-SET-04', 'logs/unity-playmode.log'),
    ('BUG-10', 'Thấp', '`Consume2.png.meta` vẫn còn dấu xung đột merge', 'Mở file `Assets/Sprites/Remake/Ingame/Consume2.png.meta`.', 'Dòng 96, 97, 137 còn `<<<<<<<<`, `========`, `>>>>>>>>` (8 ký tự). Bước F chỉ dọn dấu 7 ký tự. Unity vẫn import nên chưa lỗi nhìn thấy được. 1/1.', 'TC-REG-F', 'logs/unity-playmode.log'),
    ('BUG-11', 'Thấp', 'Renderer `FX_bullet_Boss` có material null (hồng/vô hình)', 'Đánh boss; quét Renderer active.', 'Một Renderer của đạn boss không có material hợp lệ. 1/1 (tìm thấy trong phiên quan sát boss).', 'TC-DISP-03', 'logs/unity-playmode.log'),
    ('BUG-12', 'Thấp', '91/242 chữ TMP dùng font mặc định LiberationSans', 'Quét `TMP_Text` trong scene Main.', 'Không có font null (phiên sửa đã gán lại), nhưng 91 chữ rơi về LiberationSans SDF thay vì font thiết kế (bahnschrift/Fira). Có thể sai kiểu chữ, cần xem bằng mắt.', 'TC-DISP-01', 'Reports/ClientTest/TC-DISP-01/'),
    ('BUG-13', 'Thấp', 'Fx_DangerZone luôn active, không thấy vùng cảnh báo trong trận boss', 'Chơi tới boss; quét `Fx_DangerZone`; xem ảnh chụp.', 'Object active cả khi chưa có boss; ảnh chụp trận boss không thấy vùng đỏ. Chưa kết luận được là lỗi hiển thị hay thiết kế; cần mắt người.', 'TC-COMB-09', 'Reports/ClientTest/PLAY-L10-a1/'),
]
for b in bugs:
    w('### %s — %s (%s)\n' % (b[0], b[2], b[1]))
    w('- **Cách tái hiện:** %s\n- **Hiện tượng / tần suất:** %s\n- **Ca liên quan:** %s\n- **Bằng chứng:** `Reports/ClientTest/%s` (ảnh chụp trong thư mục `Reports/ClientTest/<mã-ca>/`)\n' % (b[3], b[4], b[5], b[6]))
w('Ghi chú: BUG-13 và BUG-12 cần xác nhận bằng mắt; BUG-06 có thể là cố ý.\n')

w('## 7. Đối chiếu KT01–KT08 (Bảng 3.3 đồ án)\n')
def st(i):
    return res[i]['status']
w('| Mã | Nội dung | Ca đã chạy | Kết quả | Ghi chú |\n|---|---|---|---|---|')
w('| KT01 | Tutorial từ save mới | TC-TUT-01 (%s), TC-TUT-02 (%s) | Chưa hoàn tất | Cờ bỏ qua tutorial hoạt động; bot chưa làm được các bước tutorial (dừng ở step 0) → cần chạy tay |' % (st('TC-TUT-01'), st('TC-TUT-02')))
w('| KT02 | Joystick, đa chạm | Đường joystick bằng `PointerEventData` qua bot (mọi lần chơi) | Chưa test trên thiết bị | Mô phỏng bằng EventSystem điều khiển được người chơi; đa chạm và thả tay trên cảm ứng thật chưa kiểm |')
w('| KT03 | Thu Stardust, mỗi mảnh một lần | TC-COMB-01 (%s) | %s | Δquest = Δmass |' % (st('TC-COMB-01'), st('TC-COMB-01')))
w('| KT04 | Vệ tinh, thôn phệ | TC-COMB-07 (%s) | Một phần | Liên kết vệ tinh quan sát được; bot v2 bấm Consume 3–6 lần/lần chơi nhưng chưa đo HP/khối lượng trước-sau từng lần |' % st('TC-COMB-07'))
w('| KT05 | Thẻ HP | TC-COMB-06 (%s) | %s | MaxHp 100→105, HP hiện tại 60→63 |' % (st('TC-COMB-06'), st('TC-COMB-06')))
w('| KT06 | Ngưỡng bộ đếm, mốc thời gian | TC-COMB-02 (%s), TC-COMB-03 (%s), TC-REG-C (%s) | Đạt | 249/250/251 → 0/1/1; boss ở 180,0–180,2 s |' % (st('TC-COMB-02'), st('TC-COMB-03'), st('TC-REG-C')))
w('| KT07 | Thắng, thua, replay, màn kế | TC-COMB-14 (%s), TC-COMB-15 (%s), TC-COMB-16 (%s), TC-STATE-05 (%s), TC-STATE-09 (%s) | Một phần | Thắng đúng; thua đúng trạng thái nhưng thưởng sai (BUG-04); Next không ổn định (BUG-08); nhạc đúng nhánh không đạt (BUG-02) |' % (st('TC-COMB-14'), st('TC-COMB-15'), st('TC-COMB-16'), st('TC-STATE-05'), st('TC-STATE-09')))
w('| KT08 | Nhận thưởng, tắt mở lại, nhận lần hai | TC-QUEST-03 (%s), TC-QUEST-04 (%s), TC-SAVE-03 (%s) | Đạt | Chỉ nhận một lần; sau tải lại vẫn bị chặn |' % (st('TC-QUEST-03'), st('TC-QUEST-04'), st('TC-SAVE-03')))
w('')
w('## 8. Hồi quy các sửa A–F\n')
w('| Bước | Ca | Kết quả |\n|---|---|---|')
for i, d in [('TC-REG-A', 'A/B/C: boss ra ở mọi level'), ('TC-REG-B', 'B: pool boss bị xoá vẫn sinh boss, log rõ ràng'), ('TC-REG-C', 'C/E: thời điểm boss'), ('TC-REG-D', 'D: chỉ số Star, HP boss, nổi giận'), ('TC-REG-E', 'E: 10 stage, thứ tự, KillBoss'), ('TC-REG-F', 'F: .meta xung đột, font, Fx_DangerZone')]:
    w('| %s | %s | %s |' % (d.split(':')[0], d, st(i)))
w('\nNgoại lệ: TC-REG-F không đạt vì `Consume2.png.meta` còn dấu xung đột 8 ký tự (BUG-10); các phần còn lại của F (font không null, instance Fx_DangerZone) đạt.\n')

w('## 9. Đánh giá tiêu chí kết thúc (TestPlan mục 7.2)\n')
high = [k for k in res if True]
w('- **Ca ưu tiên Cao đã chạy:** tất cả ca đã chạy hoặc ghi rõ lý do "Không test được/Bị chặn" (TC-TUT-02: bot chưa làm tutorial; TC-BUILD-02: không có bản build). → **Đạt có điều kiện**.')
w('- **Lỗi mức Chặn đã báo cáo:** có (BUG-01) kèm cách tái hiện và log. → **Đạt**.')
w('- **Bao phủ yêu cầu:** 43/43 yêu cầu có ≥ 1 ca; yêu cầu bị giới hạn môi trường: R05 (đa chạm), build thật, mạng. → **Đạt trừ giới hạn môi trường**.')
w('- **Tỉ lệ Đạt trung thực:** %.0f%% (%d/%d); không hạ ngưỡng, thay đổi bộ test được ghi ở cuối `TestCases.md`. → **Đạt**.\n' % (100.0 * cnt['Đạt'] / total, cnt['Đạt'], total))

w('## 10. Giới hạn của lần kiểm thử\n')
w('- Bot đơn giản, chạy ×3 tốc độ ở level 2–10; không đại diện cho người chơi thật (độ khó, cảm giác chơi, thời gian phản xạ).')
w('- Mỗi level chạy độc lập từ save mới (không có nâng cấp tích luỹ, không đi tuần tự); chapter 2, 3 dùng chung 10 bộ stage nên không test riêng.')
w('- Không test: thiết bị cảm ứng thật, build Android/iOS, bản build Windows (build hỏng), Firebase/Facebook thật, mạng yếu/không mạng, đánh giá thị giác tinh (phông chữ lệch, vùng nguy hiểm).')
w('- Nguồn sát thương gán theo "nguồn gần nhất" nên có sai số; `DestroyAlienFar` là vùng collider scene, không phải kẻ gây sát thương.')
w('- Hiệu năng đo trong Editor: trung bình 17,0 ms/frame, tệ nhất 97 ms, 0 frame > 100 ms trong 21 lần chạy — chưa phản ánh điện thoại.\n')

w('## 11. Khuyến nghị\n')
w('1. Sửa BUG-01 trước mọi thứ khác (bọc `using UnityEditor...` trong `#if UNITY_EDITOR` hoặc xoá) — không build được thì không có bản chơi thử.')
w('2. Gán clip cho 5 mục nhạc (BUG-02) hoặc xác nhận nhạc được tải theo cách khác.')
w('3. Sửa Pause→Continue (BUG-03), thưởng khi thua (BUG-04), `ApplySeparation` (BUG-05), Next không ổn định (BUG-08), reset nhiệm vụ ngày (BUG-07).')
w('4. Cho người chơi thật chơi level 1, 5 và 10, nhất là level 10 (Solar Eater) và phút đầu (Chaser + hao máu vệ tinh); cân nhắc giảm hao máu vệ tinh hoặc làm nổi bật nút Consume.')
w('5. Xác nhận ý định của nút Thành tựu ẩn (BUG-06), dọn `Consume2.png.meta` (BUG-10), xem bằng mắt BUG-12/13.\n')

w('## 12. Tệp liên quan\n')
w('- Tài liệu: `Reports/ClientTest/{Brief,TestPlan,Requirements,TestCases,Traceability}.md`, `TestCases.csv`.')
w('- Kết quả thô: `Reports/ClientTest/results/` (từng ca, từng lần chạy bot `play_Lnn_aK.json`, kịch bản boss `boss_Lnn.json`, `results.json`); lịch sử `Reports/ClientTest/history/`.')
w('- Ảnh chụp: `Reports/ClientTest/<mã-ca>/` (ví dụ `PLAY-L10-a1/L10_a1_boss_fight.png`, `BOSS-L01/`). Log: `Reports/ClientTest/logs/`.')
w('- Mã nguồn test (đã gỡ khỏi `Assets`): `Reports/ClientTest/source/`. Công cụ sinh tài liệu: `Reports/ClientTest/tools/`.')
open(OUT, 'w', encoding='utf-8').write('\n'.join(L) + '\n')
print('written', OUT, len(L))
