import sys
from collections import Counter
cnt=Counter(len(t) for t in sys.stdin.read().split())
pairs=[]
for L,c in cnt.items(): pairs+= [L]*(c//2)
pairs.sort(reverse=True)
print(sum(pairs[i]*pairs[i+1] for i in range(0,len(pairs)-1,2)))
