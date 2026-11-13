import sys
M=10**5
s=bytearray([1])*(M+1);s[0]=s[1]=0
for i in range(2,int(M**.5)+1):
    if s[i]:s[i*i::i]=bytearray(len(range(i*i,M+1,i)))
p=[0]*(M+1)
for i in range(1,M+1):p[i]=p[i-1]+s[i]
d=sys.stdin.buffer.read().split();q=int(d[0]);o=[]
for t in range(q):
    l=int(d[1+2*t]);r=int(d[2+2*t])
    if l>r:l,r=r,l
    o.append(p[r]-p[l-1])
sys.stdout.write('\n'.join(map(str,o))+'\n')
