import sys
def main():
    d=sys.stdin.read().split();s=d[0];nb,ns,nc,pb,ps,pc,r=map(int,d[1:8])
    cb,cs,cc=s.count('B'),s.count('S'),s.count('C')
    def cost(x): return max(0,cb*x-nb)*pb+max(0,cs*x-ns)*ps+max(0,cc*x-nc)*pc
    lo,hi=0,r+300
    while lo<hi:
        mid=(lo+hi+1)//2
        if cost(mid)<=r: lo=mid
        else: hi=mid-1
    print(lo)
main()
