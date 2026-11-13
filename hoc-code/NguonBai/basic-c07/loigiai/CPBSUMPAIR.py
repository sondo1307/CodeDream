import sys
def cnt(a,lim):
    i,j,c=0,len(a)-1,0
    while i<j:
        if a[i]+a[j]<=lim: c+=j-i;i+=1
        else: j-=1
    return c
d=sys.stdin.buffer.read().split();t=int(d[0]);p=1;o=[]
for _ in range(t):
    n,l,r=int(d[p]),int(d[p+1]),int(d[p+2]);p+=3
    a=sorted(map(int,d[p:p+n]));p+=n
    o.append(cnt(a,r)-cnt(a,l-1))
print('\n'.join(map(str,o)))
