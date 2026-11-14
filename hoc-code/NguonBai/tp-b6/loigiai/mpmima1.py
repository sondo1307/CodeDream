import sys
lines = [l.split() for l in sys.stdin.read().split('\n') if l.strip()]
# Vi du trong sach: dong dau la n, dong hai la danh sach
if len(lines) >= 2 and len(lines[0]) == 1 and int(lines[0][0]) == sum(len(l) for l in lines[1:]):
    lines = lines[1:]
a = [int(x) for l in lines for x in l]
print(a.count(min(a)), a.count(max(a)))
