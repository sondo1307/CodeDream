import sys
a,b=map(int,sys.stdin.read().split())
print(a**b if b>=0 else int(a**b))
