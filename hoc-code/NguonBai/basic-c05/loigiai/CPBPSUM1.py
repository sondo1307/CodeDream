import sys
d=sys.stdin.buffer.read().split();n,q=int(d[0]),int(d[1])
p=[0]*(n+1)
for i in range(n):p[i+1]=p[i]+int(d[2+i])
sys.stdout.write('\n'.join(str(p[int(x)]) for x in d[2+n:2+n+q])+'\n')
