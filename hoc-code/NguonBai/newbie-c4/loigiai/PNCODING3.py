import sys
s=sys.stdin.readline().rstrip('\r\n')
print(''.join(chr((ord(c)-97-3)%26+97) if c.islower() else c for c in s))
