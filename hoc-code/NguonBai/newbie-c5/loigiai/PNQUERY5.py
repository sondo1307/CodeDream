import sys
d=sys.stdin.buffer.read().split()
m,n,q=int(d[0]),int(d[1]),int(d[2]);a=d[3:3+m*n];f=[0]*(m+1)
for t in d[3+m*n:3+m*n+q]:f[int(t)]^=1
o=[]
for i in range(m):
    r=a[i*n:(i+1)*n]
    if f[i+1]: o.append(" ".join("1" if v==b"0" else "0" for v in r))
    else: o.append(b" ".join(r).decode())
print("\n".join(o))
