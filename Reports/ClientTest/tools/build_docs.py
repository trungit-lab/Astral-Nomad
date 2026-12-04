# -*- coding: utf-8 -*-
"""Generate Requirements.md, TestCases.md, TestCases.csv, Traceability.md from design.py + results/results.json.
Usage (from Reports/ClientTest/tools): python -I build_docs.py"""
import csv, json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import design as D

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
res_path = os.path.join(OUT, "results", "results.json")
RES = json.load(open(res_path, encoding="utf-8")) if os.path.exists(res_path) else {}
NOT_RUN = "Chưa chạy"


def result(c):
    r = RES.get(c["id"], {})
    return r.get("status", NOT_RUN), r.get("actual", ""), r.get("evidence", "")


def esc(s):
    return str(s).replace("|", "\\|").replace("\n", "<br>")


# Requirements ---------------------------------------------------------
with open(os.path.join(OUT, "Requirements.md"), "w", encoding="utf-8") as f:
    f.write("# Danh sách yêu cầu và chức năng (R01–R%02d)\n\n" % len(D.REQS))
    f.write("Rút từ 13 nhóm chức năng trong brief và từ code (đường dẫn nguồn ở `TestPlan.md`). Mỗi yêu cầu là một câu kiểm chứng được.\n\n")
    f.write("| Mã | Nhóm | Yêu cầu |\n|---|---|---|\n")
    for rid, text, g in D.REQS:
        f.write("| %s | %s | %s |\n" % (rid, D.GROUPS[g], esc(text)))

# TestCases.md ---------------------------------------------------------
with open(os.path.join(OUT, "TestCases.md"), "w", encoding="utf-8") as f:
    f.write("# Đặc tả test case\n\n")
    f.write("Cấu trúc theo IEEE 829 / ISO/IEC/IEEE 29119-3. Kỹ thuật thiết kế theo ISTQB: phân vùng tương đương, giá trị biên, chuyển trạng thái, bảng quyết định, use case, hồi quy, smoke, phi chức năng. "
            "Cột **Kết quả thực tế / Trạng thái / Bằng chứng** được điền từ `results/results.json` sau khi chạy (xem `Reports/ClientTest_Report.md`). Bản mở bằng Excel: `TestCases.csv`.\n\n")
    f.write("Trạng thái hợp lệ: Đạt / Không đạt / Bị chặn / Không test được / Chưa chạy.\n\n")
    f.write("## Tổng hợp theo nhóm\n\n| Nhóm | Số ca | Đạt | Không đạt | Bị chặn | Không test được | Chưa chạy |\n|---|---:|---:|---:|---:|---:|---:|\n")
    by = {}
    for c in D.CASES:
        g = c["id"].split("-")[1]
        by.setdefault(g, []).append(c)
    tot = [0] * 6
    for g in D.GROUPS:
        cs = by.get(g, [])
        if not cs:
            continue
        cnt = [0] * 5
        for c in cs:
            s = result(c)[0]
            cnt[["Đạt", "Không đạt", "Bị chặn", "Không test được", NOT_RUN].index(s) if s in ["Đạt", "Không đạt", "Bị chặn", "Không test được", NOT_RUN] else 4] += 1
        f.write("| %s (%s) | %d | %s |\n" % (D.GROUPS[g], g, len(cs), " | ".join(map(str, cnt))))
        tot[0] += len(cs)
        for i in range(5):
            tot[i + 1] += cnt[i]
    f.write("| **Tổng** | **%d** | %s |\n\n" % (tot[0], " | ".join("**%d**" % t for t in tot[1:])))
    for g in D.GROUPS:
        cs = by.get(g, [])
        if not cs:
            continue
        f.write("## %s (%s)\n\n" % (D.GROUPS[g], g))
        for c in cs:
            st, act, ev = result(c)
            f.write("### %s — %s\n\n" % (c["id"], c["title"]))
            f.write("| Trường | Nội dung |\n|---|---|\n")
            f.write("| Yêu cầu liên quan | %s |\n| Kỹ thuật thiết kế | %s |\n| Mức ưu tiên | %s |\n| Điều kiện trước | %s |\n| Dữ liệu test | %s |\n"
                    % (", ".join(c["reqs"]), esc(c["tech"]), c["prio"], esc(c["pre"]), esc(c["data"])))
            f.write("| Các bước | %s |\n| Kết quả mong đợi | %s |\n| Kết quả thực tế | %s |\n| Trạng thái | **%s** |\n| Tự động/Thủ công | %s |\n| Bằng chứng | %s |\n\n"
                    % (esc(c["steps"]), esc(c["expected"]), esc(act) or "—", st, c["auto"], esc(ev) or "—"))

# TestCases.csv --------------------------------------------------------
cols = ["Mã", "Yêu cầu liên quan", "Tiêu đề", "Kỹ thuật thiết kế", "Mức ưu tiên", "Điều kiện trước", "Dữ liệu test", "Các bước",
        "Kết quả mong đợi", "Kết quả thực tế", "Trạng thái", "Tự động hay thủ công", "Bằng chứng"]
with open(os.path.join(OUT, "TestCases.csv"), "w", encoding="utf-8-sig", newline="") as f:
    w = csv.writer(f)
    w.writerow(cols)
    for c in D.CASES:
        st, act, ev = result(c)
        w.writerow([c["id"], ", ".join(c["reqs"]), c["title"], c["tech"], c["prio"], c["pre"], c["data"], c["steps"], c["expected"], act, st, c["auto"], ev])

# Traceability ---------------------------------------------------------
with open(os.path.join(OUT, "Traceability.md"), "w", encoding="utf-8") as f:
    f.write("# Ma trận truy vết yêu cầu × test case\n\n")
    f.write("| Yêu cầu | Nội dung rút gọn | Test case | Kết quả | Bao phủ |\n|---|---|---|---|---|\n")
    covered = 0
    for rid, text, g in D.REQS:
        cs = [c for c in D.CASES if rid in c["reqs"]]
        if cs:
            covered += 1
        sts = [result(c)[0] for c in cs]
        sm = ", ".join("%s: %s" % (c["id"], result(c)[0]) for c in cs) if cs else "—"
        run = [s for s in sts if s not in (NOT_RUN,)]
        ok = "Có ca" if cs else "**CHƯA CÓ CA**"
        f.write("| %s | %s | %s | %s | %s |\n" % (rid, esc(text[:70] + ("…" if len(text) > 70 else "")), ", ".join(c["id"] for c in cs) or "—",
                                                  "%d/%d đã chạy" % (len(run), len(cs)) if cs else "—", ok))
    f.write("\nBao phủ thiết kế: **%d/%d** yêu cầu có ít nhất một test case.\n" % (covered, len(D.REQS)))
    f.write("\n## Chi tiết kết quả theo yêu cầu\n\n| Yêu cầu | Chi tiết |\n|---|---|\n")
    for rid, text, g in D.REQS:
        cs = [c for c in D.CASES if rid in c["reqs"]]
        f.write("| %s | %s |\n" % (rid, esc("; ".join("%s=%s" % (c["id"], result(c)[0]) for c in cs) or "chưa có ca")))
print("OK: %d requirements, %d test cases" % (len(D.REQS), len(D.CASES)))

_cn = os.path.join(os.path.dirname(os.path.abspath(__file__)), "changes_note.md")
if os.path.exists(_cn):
    with open(os.path.join(OUT, "TestCases.md"), "a", encoding="utf-8") as f:
        f.write(open(_cn, encoding="utf-8").read())
