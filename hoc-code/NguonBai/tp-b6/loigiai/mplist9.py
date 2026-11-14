import sys
lines = sys.stdin.read().split('\n')
while len(lines) < 2:
    lines.append('')
a = [int(x) for x in lines[0].split()]
b = [int(x) for x in lines[1].split()]
c = a + b
print(*c)
