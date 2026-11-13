import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1]);a=list(map(int,d[2:2+n]))
    def boxes(M):
        c=1;s=0
        for v in a:
            if s+v<=M: s+=v
            else: c+=1;s=v
        return c
    lo,hi=max(a),sum(a)
    while lo<hi:
        mid=(lo+hi)//2
        if boxes(mid)<=k: hi=mid
        else: lo=mid+1
    print(lo)
main()
