import sys
s=sys.stdin.readline().rstrip('\r\n')
t=sys.stdin.read().split();n=int(t[0])
for k in range(n):
    i=int(t[1+2*k]);j=int(t[2+2*k])
    s=s[i-1:j]+s[:i-1]+s[j:]
print(s)
