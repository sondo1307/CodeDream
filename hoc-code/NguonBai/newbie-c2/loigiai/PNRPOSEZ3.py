import sys
d=list(map(int,sys.stdin.buffer.read().split()))
a,b,r=d[:3]
print("YES" if a*a+b*b<=4*r*r else "NO")
