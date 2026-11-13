import sys
d=list(map(int,sys.stdin.buffer.read().split()))
n=d[0];print("YES" if n%3==0 and n>3 else "NO")
