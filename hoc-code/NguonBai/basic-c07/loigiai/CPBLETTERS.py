import sys
from bisect import bisect_left
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);m=int(d[1])
    pre=[0]*(n+1)
    for i in range(n):pre[i+1]=pre[i]+int(d[2+i])
    out=[]
    for j in range(m):
        b=int(d[2+n+j]);f=bisect_left(pre,b)
        out.append('%d %d'%(f,b-pre[f-1]))
    print('\n'.join(out))
main()
