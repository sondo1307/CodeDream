import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:]
s=0
for i in range(n):
    s+=int(a[i*n+i])
    if n-1-i!=i: s+=int(a[i*n+n-1-i])
print(s)
