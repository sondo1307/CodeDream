import sys
lines = sys.stdin.read().split('\n')
c = lines[0][0] if lines[0] else ' '
print(ord(c))
print(chr(int(lines[1])))
