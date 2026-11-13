import sys
d=list(map(int,sys.stdin.buffer.read().split()))
import math
x=d[0];s=math.isqrt(8*x+1);print("YES" if s*s==8*x+1 else "NO")
