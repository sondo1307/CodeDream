import sys
from array import array
def main():
    data=sys.stdin.buffer.read().split()
    n=int(data[0]);m=int(data[1])
    A=list(map(int,data[2:2+n]));B=list(map(int,data[2+n:2+n+m]))
    M=max(max(A),max(B))
    spf=array('i',range(M+1))
    r=int(M**0.5)
    ps=[]
    sieve=bytearray([1])*(r+1)
    for i in range(2,r+1):
        if sieve[i]:
            ps.append(i)
            sieve[i*i::i]=bytearray(len(range(i*i,r+1,i)))
    for p in reversed(ps):
        cnt=len(range(p*p,M+1,p))
        spf[p*p::p]=array('i',[p])*cnt
    def fac(lst):
        d={}
        for x in lst:
            while x>1:
                p=spf[x]
                x//=p
                d[p]=d.get(p,0)+1
        return d
    da=fac(A);db=fac(B)
    MOD=10**9+7
    res=1
    for p,e in da.items():
        f=db.get(p)
        if f: res=res*pow(p,min(e,f),MOD)%MOD
    print(res)
main()
