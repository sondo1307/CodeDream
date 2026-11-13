import sys
import numpy as np
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);A=np.array(list(map(int,d[1:1+6*n])),dtype=np.int64).reshape(n,6)
    # orient counter-clockwise
    def cr(ax,ay,bx,by,cx,cy): return (bx-ax)*(cy-ay)-(by-ay)*(cx-ax)
    ar=cr(A[:,0],A[:,1],A[:,2],A[:,3],A[:,4],A[:,5])
    neg=ar<0
    A[neg]=A[neg][:,[0,1,4,5,2,3]];ar=np.abs(ar)
    order=np.argsort(-ar,kind='stable');A=A[order];ar=ar[order]
    dp=np.ones(n,dtype=np.int64)
    pts=[(A[:,0],A[:,1]),(A[:,2],A[:,3]),(A[:,4],A[:,5])]
    for j in range(n):
        if j==0: continue
        I=A[:j];ok=ar[:j]>ar[j]
        e=[(I[:,0],I[:,1],I[:,2],I[:,3]),(I[:,2],I[:,3],I[:,4],I[:,5]),(I[:,4],I[:,5],I[:,0],I[:,1])]
        for px,py in ((A[j,0],A[j,1]),(A[j,2],A[j,3]),(A[j,4],A[j,5])):
            for ax,ay,bx,by in e:
                ok&=((bx-ax)*(py-ay)-(by-ay)*(px-ax))>=0
        if ok.any(): dp[j]=dp[:j][ok].max()+1
    r=int(dp.max())
    print(r if r>=2 else 0)
main()
