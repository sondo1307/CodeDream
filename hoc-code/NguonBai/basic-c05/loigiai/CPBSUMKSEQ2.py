import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);k=abs(int(d[1]));cnt={0:1};s=0;r=0
for x in map(int,d[2:2+n]):
    s=(s+x)%k;c=cnt.get(s,0);r+=c;cnt[s]=c+1
print(r)
