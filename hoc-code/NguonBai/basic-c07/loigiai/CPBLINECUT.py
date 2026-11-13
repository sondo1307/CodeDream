import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1]);l=list(map(int,d[2:2+n]))
    lo,hi=0,max(l)
    while lo<hi:
        mid=(lo+hi+1)//2
        if sum(x//mid for x in l)>=k: lo=mid
        else: hi=mid-1
    print(lo)
main()
