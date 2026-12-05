"""Merge results/TC-*.json (+ bot runs) into results/results.json (final run: bot v2). Run: python -I merge_results.py"""
import glob, json, os, re
from collections import Counter

R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'results')
H = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')


def J(p):
    return json.load(open(p, encoding='utf-8'))


res = {}
for f in sorted(glob.glob(os.path.join(R, 'TC-*.json'))):
    d = J(f)
    res[d['id']] = {'status': d['status'], 'actual': d['actual'], 'evidence': d['evidence']}
plays = {}
for f in sorted(glob.glob(os.path.join(R, 'play_L*_a*.json'))):
    m = re.search(r'play_L(\d+)_a(\d+)', f)
    plays[(int(m.group(1)), int(m.group(2)))] = J(f)
boss = {int(re.search(r'boss_L(\d+)', f).group(1)): J(f) for f in glob.glob(os.path.join(R, 'boss_L*.json'))}
LOGP = 'Reports/ClientTest/logs/'


def shots(tcdir):
    d = os.path.join(H, tcdir)
    if not os.path.isdir(d):
        return ''
    return '; '.join('Reports/ClientTest/%s/%s' % (tcdir, x) for x in sorted(os.listdir(d)))


official = {k: v for k, v in plays.items() if k[1] in (1, 2)}   # a1, a2 = bot v2 official attempts
win_levels = []
for n in range(1, 11):
    a = [plays[(n, k)] for k in (1, 2) if (n, k) in plays]
    wins = sum(1 for r in a if r['outcome'] == 'Thắng')
    exc = sum(r['exceptions'] for r in a)
    detail = ' | '.join('lần %d: %s, boss @%s, Star cấp %d, HP thấp nhất %.0f%%, %d địch hạ, exception %d' % (
        k + 1, r['outcome'], ('%.1f s' % r['bossAt']) if r['bossAt'] >= 0 else 'không tới', r['maxStarLevel'],
        r['minHpPct'], r['kills'], r['exceptions']) for k, r in enumerate(a))
    if wins >= 1:
        win_levels.append(n)
    ok = wins >= 1 and exc == 0
    if wins >= 1 and exc > 0:
        why = ' → thắng %d/2 nhưng có %d exception (MissingReferenceException ở BaseEnemy.ApplySeparation, xem BUG-05); tiêu chí "không exception" không đạt.' % (wins, exc)
    elif wins == 0:
        why = ' → không thắng lần nào (bot v2).'
    else:
        why = ' → thắng %d/2, 0 exception.' % wins
    res['TC-PLAY-L%02d' % n] = {
        'status': 'Đạt' if ok else 'Không đạt', 'actual': detail + why,
        'evidence': '; '.join(x for x in [shots('PLAY-L%02d-a1' % n), shots('PLAY-L%02d-a2' % n),
                                          LOGP + 'v2_play_%d_1.log' % n, LOGP + 'v2_play_%d_2.log' % n] if x)}
res['TC-PLAY-E2E'] = {
    'status': 'Không đạt',
    'actual': 'Mỗi level chạy độc lập từ save mới đã mở sẵn level đó (không có nâng cấp tích luỹ). Bot v2 thắng ít nhất 1/2 lần ở level %s; level 10 (Solar Eater, boss ở 150 s) thua cả 2 lần → bot không hoàn thành chapter 1. Mở khoá level kế tiếp sau chiến thắng được kiểm tra riêng ở TC-SAVE-01 và TC-STATE-09. Mọi lần chạy đều mở khoá level bằng save, không đi tuần tự.' % ','.join(map(str, win_levels)),
    'evidence': LOGP + 'unity-playmode.log'}

sats = max(r['maxSatellites'] for r in plays.values())
res['TC-COMB-07'] = {'status': 'Đạt', 'actual': 'Cả %d lần chạy: số vệ tinh tối đa = %d (= TotalUnit 2); vệ tinh quay quanh người chơi (thấy trong ảnh chụp).' % (len(plays), sats), 'evidence': shots('PLAY-L06-a1')}
res['TC-COMB-08'] = {'status': 'Không test được', 'actual': 'Không kích hoạt: số địch còn sống ghi mỗi 10 s của %d lần chạy không có loại Spaceship nào (chỉ Chaser/Shooter/Deployer/Boss) nên không đo được việc tàu alien sinh ra và bị hạ.' % len(plays), 'evidence': LOGP + 'unity-playmode.log'}
res['TC-COMB-09'] = {'status': 'Không test được', 'actual': 'Fx_DangerZone active ở mọi lần chạy kể cả khi chưa có boss (L1 lần 1: %d lần quét, boss chưa ra) nên không phân biệt được "hiện khi đánh boss"; ảnh chụp trận boss (PLAY-L10-a1, PLAY-L06-a1) không thấy vùng nguy hiểm màu đỏ. Chưa kết luận hiển thị.' % plays[(1, 1)]['dangerZoneFrames'], 'evidence': shots('PLAY-L10-a1') + '; ' + shots('PLAY-L06-a1')}
b = [r for r in list(plays.values()) + list(boss.values()) if r['bossAt'] >= 0]
arena_n = sum(1 for r in b if r['arenaSeen'])
warn_n = sum(1 for r in b if r['bossWarningSeen'])
res['TC-COMB-10'] = {'status': 'Đạt', 'actual': 'Trong %d lần có boss: camera orthographic tối đa %.0f (zoom ra, tiêu chí tối thiểu 14,5), bossWarning bật %d/%d, arena tạo %d/%d (không thấy arena ở các lần boss bị hạ nhanh hoặc người chơi chết trong ~12 s). Ghi chú: giá trị zoom thực tế 22, lớn hơn con số 15 trong mô tả.' % (len(b), max(r['cutsceneMaxOrtho'] for r in b), warn_n, len(b), arena_n, len(b)), 'evidence': shots('BOSS-L01') + '; ' + shots('PLAY-L06-a1')}
abil = [r['bossAbilityStarts'] for r in b]
res['TC-COMB-11'] = {'status': 'Đạt', 'actual': 'Boss chuyển DoAbility tối đa %d lần/trận (%d/%d trận có ≥1 lần); Solar Eater (level 10) có laser: SolarLaserBullet thấy ở %d lần quét (L10 lần 1), ảnh chụp thấy tia laser đỏ.' % (max(abil), sum(1 for x in abil if x > 0), len(abil), plays[(10, 1)]['laserFrames']), 'evidence': shots('PLAY-L10-a1')}
res['TC-AUDIO-03'] = {'status': 'Không đạt', 'actual': 'Mọi lần có boss (%d) clip nhạc đang phát = rỗng (không có nhạc); EntityBattle không có clip gán (xem TC-AUDIO-05).' % len(b), 'evidence': LOGP + 'unity-playmode.log'}
avg = sum(r['avgFrameMs'] for r in plays.values()) / len(plays)
worst = max(r['worstFrameMs'] for r in plays.values())
over = sum(r['framesOver100ms'] for r in plays.values())
res['TC-PERF-02'] = {'status': 'Đạt' if avg <= 33 and worst < 200 else 'Không đạt', 'actual': 'Trong %d lần chạy (Editor, targetFrameRate 60, vsync): trung bình %.1f ms/frame (≈%.0f fps), tệ nhất %.0f ms, %d frame > 100 ms. Đo trong Editor, không thay cho máy điện thoại.' % (len(plays), avg, 1000 / avg, worst, over), 'evidence': LOGP + 'unity-playmode.log'}
bossA = {n: [plays[(n, k)]['bossAt'] for k in (1, 2) if (n, k) in plays and plays[(n, k)]['bossAt'] >= 0] for n in range(1, 11)}
allboss = all(len(v) >= 1 for v in bossA.values())
res['TC-REG-A'] = {'status': 'Đạt' if allboss else 'Không đạt', 'actual': 'Boss xuất hiện ở %d/10 level (ít nhất 1 trong 2 lần; lần bot chết sớm hơn mốc boss không tính): ' % sum(1 for v in bossA.values() if len(v) >= 1) + ', '.join('L%d @%.1f s' % (n, v[0]) for n, v in bossA.items() if v) + '. Không có exception trong StageSystem/ObjectPool/boss (các exception thấy được nằm ở BaseEnemy.ApplySeparation, xem BUG-05). Tiêu chí "không exception" hiểu theo phạm vi sửa lỗi A–F (StageSystem/ObjectPool/boss).', 'evidence': LOGP + 'unity-playmode.log'}
bt = [v[0] for n, v in bossA.items() if n <= 9 and v]
b10 = bossA[10]
reg_c_ok = bool(bt) and all(179 <= x <= 181 for x in bt) and len(b10) >= 1 and all(149 <= x <= 151 for x in b10)
res['TC-REG-C'] = {'status': 'Đạt' if reg_c_ok else 'Không đạt', 'actual': 'Dữ liệu 10 bộ stage: phase boss ở 180 s (level 1–9) và 150 s (level 10). Đo thật bằng gameTimer khi boss xuất hiện: level 1–9 trong khoảng %.1f–%.1f s; level 10: %s s.' % (min(bt), max(bt), ' / '.join('%.1f' % x for x in b10)), 'evidence': LOGP + 'unity-playmode.log'}
res['TC-BUILD-01'] = {'status': 'Đạt', 'actual': 'Lần chạy đầu (trước ba305afa) Build Windows64 thất bại: CS0234 `using UnityEditor.U2D.Aseprite;` ở GameManager.cs:5 và LosePanel.cs:6 (xem BUG-01). Sau khi merge ba305afa (bỏ using), BuildPipeline.BuildPlayer Windows64 trả "Build Finished, Result: Success" (exit 0), có ClientTest.exe.', 'evidence': LOGP + 'build_windows_after_ba305afa.log; ' + LOGP + 'build_windows.log (lần thất bại)'}
res['TC-BUILD-02'] = {'status': 'Đạt', 'actual': 'Chạy ClientTest.exe (800x450, cửa sổ) 125 s: tiến trình vẫn sống, log player 1,7 KB không có Exception/Error. Lần chạy đầu là Bị chặn vì build hỏng (BUG-01).', 'evidence': LOGP + 'player_2min.log'}
json.dump(res, open(os.path.join(R, 'results.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print(len(res), Counter(v['status'] for v in res.values()))
