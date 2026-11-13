import sys
from itertools import combinations
idx={};c=0;al='abcdefghijklmnopqrstuvwxyz'
for L in range(1,6):
    for t in combinations(al,L):
        c+=1;idx[''.join(t)]=c
d=sys.stdin.read().split();n=int(d[0])
print('\n'.join(str(idx.get(w,0)) for w in d[1:1+n]))
