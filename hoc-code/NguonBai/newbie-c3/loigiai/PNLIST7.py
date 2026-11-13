import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=[x for x in map(int,d[1:1+n]) if x>=0]
print('%.2f'%(sum(a)/len(a)) if a else -1)
