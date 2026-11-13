n=int(input())
b=[(50,1678),(100,1734),(200,2014),(300,2536),(10**18,2834)]
t=0;prev=0
for lim,p in b:
    if n>prev: t+=(min(n,lim)-prev)*p
    prev=lim
print(t)
