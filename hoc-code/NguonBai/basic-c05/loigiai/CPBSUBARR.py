import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);cnt={0:1};s=0;r=0
for x in d[1:1+n]:
    s+=int(x)-1;c=cnt.get(s,0);r+=c;cnt[s]=c+1
print(r)
