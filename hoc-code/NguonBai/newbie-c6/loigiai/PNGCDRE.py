import sys
a,b=map(int,sys.stdin.read().split())
def g(a,b): return a if b==0 else g(b,a%b)
print(g(a,b))
