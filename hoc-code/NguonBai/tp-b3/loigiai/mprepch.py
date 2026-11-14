import sys
line = sys.stdin.readline().rstrip('\r\n').strip()
c = line[0] if line else ''
print(c * 10)
