import sys
d=sys.stdin.buffer.read().split()
m=int(d[0]);n=int(d[1])
g=[d[2+i*n:2+(i+1)*n] for i in range(m)]
b=w=0
for i in range(m-1):
    r=g[i];s=g[i+1]
    for j in range(n-1):
        tl=r[j];tr=r[j+1];bl=s[j];br=s[j+1]
        if tl==b'3' and tr==b'1' and bl==b'0' and br==b'2': b+=1
        elif tl==b'2' and tr==b'0' and bl==b'1' and br==b'3': w+=1
print(b,w)
