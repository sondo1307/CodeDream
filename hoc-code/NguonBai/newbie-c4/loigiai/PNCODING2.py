import sys
s=sys.stdin.readline().rstrip('\r\n')
print(''.join(chr(219-ord(c)) if c.islower() else c for c in s))
