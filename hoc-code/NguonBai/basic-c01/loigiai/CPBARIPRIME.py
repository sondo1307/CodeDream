import sys
data=sys.stdin.buffer.read().split()
n,x,y=int(data[0]),int(data[1]),int(data[2])
A=list(map(int,data[3:3+n]))
N=max(A)+1
sv=bytearray([1])*N; sv[0]=0
if N>1: sv[1]=0
i=2
while i*i<N:
    if sv[i]: sv[i*i::i]=bytes(len(range(i*i,N,i)))
    i+=1
print(sum(1 for a in A if sv[a] and a>=x and (a-x)%y==0))
