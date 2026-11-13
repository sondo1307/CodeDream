import sys
t=sys.stdin.buffer.read().split()
a=t[0];b=t[1];n=int(t[2])
out=[]
for k in range(n):
    i=int(t[3+k])-1
    out.append("YES" if a[i]==b[i] else "NO")
sys.stdout.write("\n".join(out)+"\n")
