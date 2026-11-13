import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);k=int(d[1]);a=[x for x in map(int,d[2:2+n]) if x%k==0]
print('%.2f'%(sum(a)/len(a)) if a else -1)
