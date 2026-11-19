import sys
lines = sys.stdin.read().split('\n')
n = int(lines[0].strip()) if lines and lines[0].strip() else 0
BAT_BUOC = ["TEN", "VAN DE", "NGUOI DUNG", "MUC TIEU", "PHAM VI", "KIEM THU"]
co = set()
for ln in lines[1:1 + n]:
    if ':' not in ln:
        continue
    k, v = ln.split(':', 1)
    k = k.strip()
    if v.strip():
        co.add(k)
thieu = [m for m in BAT_BUOC if m not in co]
if not thieu:
    print("DAC TA DAY DU")
else:
    print(f"Thieu {len(thieu)} muc:")
    for m in thieu:
        print(f"- {m}")
