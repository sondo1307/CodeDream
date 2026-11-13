import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=list(map(int,d[1:1+n]))
M=10**6+1
sv=bytearray([1])*M; sv[0]=sv[1]=0
for i in range(2,int(M**0.5)+1):
    if sv[i]: sv[i*i::i]=bytearray(len(range(i*i,M,i)))
best=0;cnt=0;cur=0
for x in a:
    cur=cur+1 if x>1 and sv[x] else 0
    if cur>best: best=cur;cnt=1
    elif cur==best and cur>0: cnt+=1
print(cnt,best)
