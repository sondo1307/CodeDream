import sys
lines=sys.stdin.read().split('\n')
s=lines[0].rstrip('\r');m=int(lines[1])
out=[]
for k in range(m):
    ch=lines[2+k].rstrip('\r')
    ch=ch.strip()[:1] if ch.strip() else ch[:1]
    out.append(str(s.count(ch)))
print("\n".join(out))
