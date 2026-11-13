import sys
d=sys.stdin.read().split(); k=int(d[0]); s=d[1] if len(d)>1 else ''
print(''.join(c for i,c in enumerate(s,1) if i%k))
