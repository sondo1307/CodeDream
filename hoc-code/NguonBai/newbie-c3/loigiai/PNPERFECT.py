import sys
n=int(sys.stdin.read().split()[0])
s=0;d=1
while d*d<=n:
    if n%d==0:
        s+=d
        if d*d!=n: s+=n//d
    d+=1
print("YES" if s-n==n else "NO")
