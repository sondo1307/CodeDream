import sys
d=list(map(int,sys.stdin.buffer.read().split()))
n=d[0];p=d[1];A=d[2:2+p];q=d[2+p];B=d[3+p:3+p+q]
s=set(A);s.update(B)
print('WIN' if all(i in s for i in range(1,n+1)) else 'LOSE')
