import sys
lines = [l for l in sys.stdin.read().split('\n') if l.strip()]
if len(lines) >= 3:
    t = ' '.join(lines).split()
    n = int(t[0])
    a = sorted(map(int, t[1:1 + n]))
    b = sorted(map(int, t[1 + n:1 + 2 * n]))
else:
    a = sorted(map(int, lines[0].split()))
    b = sorted(map(int, lines[1].split()))
print("YES" if a == b else "NO")
