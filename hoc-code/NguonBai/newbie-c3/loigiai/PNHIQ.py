import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
print("YES" if all(float(x)>=8.0 for x in d[1:n+1]) else "NO")
