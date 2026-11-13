import sys
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);D=int(d[1])
    t=sorted((int(d[2+2*i]),d[3+2*i]) for i in range(n))
    cnt={};l=0;dist=0;best=0
    for r in range(n):
        x,f=t[r]
        c=cnt.get(f,0)
        if c==0:dist+=1
        cnt[f]=c+1
        while x-t[l][0]>D:
            g=t[l][1];cnt[g]-=1
            if cnt[g]==0:dist-=1
            l+=1
        if dist>best:best=dist
    print(best)
main()
