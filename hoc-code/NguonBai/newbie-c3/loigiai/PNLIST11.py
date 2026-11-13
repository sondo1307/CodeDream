import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);x=int(d[1]);a=d[2:2+n];c=0;r=[]
for t in a:
    if int(t)%2==0:
        c+=1
        if c==x: break
    r.append(t.decode())
print(' '.join(r) if r else -1)
