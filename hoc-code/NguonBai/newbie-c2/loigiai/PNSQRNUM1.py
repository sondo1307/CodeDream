import sys
d=list(map(int,sys.stdin.buffer.read().split()))
import math
n=d[0];print("YES" if math.isqrt(n)**2==n else "NO")
