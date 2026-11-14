import sys
d = list(map(int, sys.stdin.read().split()))
n = d[0]
a = d[1:1 + n]
def out():
    print(' '.join(map(str, a)))
a.append(2025); out()
a.insert((len(a) + 1) // 2, 15); out()
a.pop(); out()
a.pop(0); out()
if len(a) >= 2:
    a.pop(-2)
out()
a.sort(); out()
a.sort(reverse=True); out()
