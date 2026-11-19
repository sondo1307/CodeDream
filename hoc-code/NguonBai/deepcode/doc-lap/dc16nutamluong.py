import sys
s = sys.stdin.read()
v = 5
for c in s:
    if c == '+':
        v = min(10, v + 1)
    elif c == '-':
        v = max(0, v - 1)
print(f"{v // 10}.{v % 10}")
