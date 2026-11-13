import sys
s=list(sys.stdin.readline().rstrip('\r\n'))
t=sys.stdin.read().split();n=int(t[0])
for k in range(n):
    i=int(t[1+2*k])-1;j=int(t[2+2*k])-1
    s[i],s[j]=s[j],s[i]
print("".join(s))
