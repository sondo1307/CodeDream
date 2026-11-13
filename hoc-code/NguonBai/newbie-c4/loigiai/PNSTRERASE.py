import sys
t=sys.stdin.read().split()
s=t[0];i=int(t[1]);j=int(t[2])
print(s[:i-1]+s[j:])
