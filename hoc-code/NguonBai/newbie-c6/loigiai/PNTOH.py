import sys
n=int(sys.stdin.read().split()[0])
out=[]
def h(n,a,b,c):
    if n==1:
        out.append("1 %s -> %s"%(a,c)); return
    h(n-1,a,c,b)
    out.append("%d %s -> %s"%(n,a,c))
    h(n-1,b,a,c)
h(n,'A','B','C')
sys.stdout.write("\n".join(out)+"\n")
