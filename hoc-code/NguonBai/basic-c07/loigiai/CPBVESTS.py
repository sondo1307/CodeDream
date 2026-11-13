import sys
d=sys.stdin.buffer.read().split();n,m,x,y=map(int,d[:4])
a=sorted((int(d[4+i]),i+1) for i in range(n));b=sorted((int(d[4+n+j]),j+1) for j in range(m))
i=j=0;o=[]
while i<n and j<m:
    if b[j][0]<a[i][0]-x: j+=1
    elif b[j][0]>a[i][0]+y: i+=1
    else: o.append('%d %d'%(a[i][1],b[j][1]));i+=1;j+=1
print(len(o))
if o: print('\n'.join(o))
