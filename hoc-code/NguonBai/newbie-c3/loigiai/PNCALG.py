import sys
m,n=map(int,sys.stdin.read().split()[:2])
def so(x):
    k=(x+1)//2; return k*k
def ch(x):
    k=x//2; return k*(k+1)
print((so(m)*ch(n)+ch(m)*so(n))%(10**9+7))
