import sys
from bisect import bisect_left
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);m=int(d[1])
    pre=[0]*(n+1)
    for i in range(n):pre[i+1]=pre[i]+int(d[2+2*i])*int(d[3+2*i])
    b=2+2*n
    print('\n'.join(str(bisect_left(pre,int(d[b+j]))) for j in range(m)))
main()
