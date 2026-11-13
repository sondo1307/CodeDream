import sys
t=sys.stdin.read().split()
k=int(t[0]);x=t[1] if len(t)>1 else "";y=t[2] if len(t)>2 else ""
ok=len(x)==len(y) and all(abs(ord(a)-ord(b))<=k for a,b in zip(x,y))
print("YES" if ok else "NO")
