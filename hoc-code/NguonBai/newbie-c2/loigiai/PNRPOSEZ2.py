import sys
d=list(map(int,sys.stdin.buffer.read().split()))
r,a,b=d[:3]
print("YES" if 2*r<=min(a,b) else "NO")
