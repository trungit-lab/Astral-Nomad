import glob, os
L = '../Logs/'
def filt(src, dst, maxlines=4000):
    out = []
    for l in open(src, encoding='utf-8', errors='replace'):
        s = l.rstrip()
        if s.startswith('[CT') or ('Exception' in s[:200] and not s.startswith('  at')) or 'error CS' in s:
            out.append(s[:400])
    open(dst, 'w', encoding='utf-8').write('\n'.join(out[:maxlines]))
    return len(out)
print(filt(L + 'run4.log', 'logs/unity-playmode.log'))
for f in sorted(glob.glob(L + 'v2_play_*.log')) + sorted(glob.glob(L + 'v2_boss_*.log')) + [L + 'play_1_3.log']:
    n = os.path.basename(f).replace('.log', '')
    filt(f, 'logs/' + n + '.log', 800)
lines = open(L + 'build.log', encoding='utf-8', errors='replace').read().splitlines()
keep = sorted(set(l[:300] for l in lines if 'error CS' in l or 'CT-BUILD' in l))
open('logs/build_windows.log', 'w', encoding='utf-8').write(
    'Unity 6000.3.9f1 -batchmode -executeMethod ClientBuild.Windows (scenes from EditorBuildSettings, StandaloneWindows64)\nexit code 3 (BuildResult != Succeeded)\n' + '\n'.join(keep))
