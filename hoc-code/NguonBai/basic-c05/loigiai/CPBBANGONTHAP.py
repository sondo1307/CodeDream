import sys
d=sys.stdin.buffer.read().split();n=[int(d[0]),int(d[1]),int(d[2])];p=3;S=[]
for k in range(3):
    h=list(map(int,d[p:p+n[k]]));p+=n[k]
    s=set([0]);t=0
    for x in reversed(h):t+=x;s.add(t)
    S.append(s)
print(max(S[0]&S[1]&S[2]))
