import sys
L,R=map(int,sys.stdin.read().split())
if L>R: L,R=R,L
N=R+1
sv=bytearray([1])*N; sv[0]=0
if N>1: sv[1]=0
i=2
while i*i<N:
    if sv[i]: sv[i*i::i]=bytes(len(range(i*i,N,i)))
    i+=1
res=[str(p) for p in range(L,N) if sv[p]]
sys.stdout.write(str(len(res))+"\n"+" ".join(res)+"\n")
