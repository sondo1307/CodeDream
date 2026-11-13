import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1]);cnt={0:1};s=0;r=0
for x in map(int,d[2:2+n]):
    s+=x;r+=cnt.get(s-k,0);cnt[s]=cnt.get(s,0)+1
print(r)
