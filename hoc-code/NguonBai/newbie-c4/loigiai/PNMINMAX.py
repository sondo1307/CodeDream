import sys
s=sys.stdin.readline().strip()
d=sorted(s)
mx=''.join(reversed(d))
i=next(j for j,c in enumerate(d) if c!='0')
mn=d[i]+''.join(d[:i]+d[i+1:])
print(mn);print(mx)
