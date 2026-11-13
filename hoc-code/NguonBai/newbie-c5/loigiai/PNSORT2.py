import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
k=int(d[1+n])
print(' '.join(map(str,sorted(list(map(int,a))+[k],reverse=True))))
