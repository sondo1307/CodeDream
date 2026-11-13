import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:n+1]))
print("YES" if all(a[i]<a[i+1] for i in range(n-1)) else "NO")
