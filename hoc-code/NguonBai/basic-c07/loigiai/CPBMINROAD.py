import sys
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);A=int(d[1]);B=int(d[2])
    t=sorted((int(d[3+2*i]),int(d[4+2*i])) for i in range(n))
    need=[0,A,B];c=[0,0,0];l=0;best=-1
    for r in range(n):
        c[t[r][1]]+=1
        while c[1]>=A and c[2]>=B:
            v=t[r][0]-t[l][0]
            if best<0 or v<best:best=v
            c[t[l][1]]-=1;l+=1
    print(best)
main()
