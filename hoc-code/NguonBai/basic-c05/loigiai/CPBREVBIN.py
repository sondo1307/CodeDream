import sys
d=sys.stdin.buffer.read().split();s=d[0].decode();n=len(s);q=int(d[1]);D=[0]*(n+2);p=2
for _ in range(q):
    l=int(d[p]);r=int(d[p+1]);p+=2;D[l]^=1;D[r+1]^=1
o=[];c=0
for i in range(n):
    c^=D[i+1];o.append('1' if (s[i]=='1')^c else '0')
print(''.join(o))
