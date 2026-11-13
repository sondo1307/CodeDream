import sys
s=sys.stdin.readline().strip()
print(''.join(dict.fromkeys(s)))
