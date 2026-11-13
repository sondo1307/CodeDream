import sys
d=sys.stdin.read().split(); n=int(d[0])
a=list(map(int,d[1:1+2*n:2])); b=list(map(int,d[2:2+2*n:2]))
g1=sorted([i for i in range(n) if a[i]<=b[i]],key=lambda i:a[i])
g2=sorted([i for i in range(n) if a[i]>b[i]],key=lambda i:-b[i])
ta=tb=0
for i in g1+g2:
    ta+=a[i]; tb=max(tb,ta)+b[i]
print(tb)
