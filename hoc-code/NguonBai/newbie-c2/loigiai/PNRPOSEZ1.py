import sys
d=list(map(int,sys.stdin.buffer.read().split()))
a,b,c,e=d[:4]
a,b=sorted((a,b));c,e=sorted((c,e))
print("YES" if c<=a and e<=b else "NO")
