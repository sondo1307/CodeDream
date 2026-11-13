import sys
d=sys.stdin.read().split(); n=int(d[0]); s=int(d[1]); a=list(map(int,d[2:2+n]))
idx=sorted(range(n),key=lambda i:(-a[i],i)); seen=set(); res=[]
for i in idx:
    if a[i] in seen: continue
    seen.add(a[i]); c=s//a[i]
    if c: res.append((i+1,c)); s-=c*a[i]
print(sum(c for _,c in res))
for i,c in res: print(i,c)
