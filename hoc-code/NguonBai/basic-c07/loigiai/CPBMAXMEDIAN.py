import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1])
    a=sorted(map(int,d[2:2+n]));b=a[n//2:]
    lo,hi=b[0],b[0]+k
    while lo<hi:
        mid=(lo+hi+1)//2
        need=0
        for v in b:
            if v>=mid: break
            need+=mid-v
            if need>k: break
        if need<=k: lo=mid
        else: hi=mid-1
    print(lo)
main()
