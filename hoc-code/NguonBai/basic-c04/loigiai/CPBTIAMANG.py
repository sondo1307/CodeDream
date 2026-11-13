import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);seen=set();o=[]
for x in d[1:1+n]:
    if x not in seen:seen.add(x);o.append(x.decode())
print(' '.join(o))
