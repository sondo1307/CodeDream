import sys
s=sys.stdin.readline().rstrip('\r\n')
c=sum(1 for ch in s if 'a'<=ch<='z')
print(c);print(s.upper())
