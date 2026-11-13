import sys
import numpy as np
DT=np.uint32;BIG=np.iinfo(DT).max;SMALL=0
def lift(cmin,cmax,K,lim):
    # max width of column window with max-min<=K, for every row of cmin/cmax
    B,N=cmin.shape
    tmn=[cmin];tmx=[cmax];k=1
    while (1<<k)<=lim:
        h=1<<(k-1)
        tmn.append(np.minimum(tmn[-1][:,:-h],tmn[-1][:,h:]))
        tmx.append(np.maximum(tmx[-1][:,:-h],tmx[-1][:,h:]))
        k+=1
    ln=np.zeros((B,N),dtype=np.int32)
    curmn=np.full((B,N),BIG,dtype=DT);curmx=np.full((B,N),SMALL,dtype=DT)
    r=np.arange(N,dtype=np.int32)[None,:]
    for k in range(len(tmn)-1,-1,-1):
        s=1<<k
        idx=r-ln-s+1
        W=tmn[k].shape[1]
        ci=np.clip(idx,0,W-1)
        nm=np.minimum(curmn,np.take_along_axis(tmn[k],ci,axis=1))
        nx=np.maximum(curmx,np.take_along_axis(tmx[k],ci,axis=1))
        ok=(idx>=0)&((nx-nm)<=K)
        ln=np.where(ok,ln+s,ln);curmn=np.where(ok,nm,curmn);curmx=np.where(ok,nx,curmx)
    return ln.max(axis=1)
def bands(g,K):
    M,N=g.shape
    A=np.zeros((M,M),dtype=np.int64)
    roww=lift(g,g,K,N)
    for t in range(M):
        cmin=np.minimum.accumulate(g[t:],axis=0)
        cmax=np.maximum.accumulate(g[t:],axis=0)
        good=((cmax-cmin)<=K).any(axis=1)
        B=int(good.sum())  # band validity is monotone in b
        if B==0: continue
        F=int(((cmax.max(axis=1)-cmin.min(axis=1))<=K).sum())  # whole band valid
        w=np.full(B,N,dtype=np.int64)
        if F<B: w[F:]=lift(cmin[F:B],cmax[F:B],K,int(roww[t]))
        A[t,t:t+B]=w*np.arange(1,B+1)
    return A
def best_split(A):
    M=A.shape[0]
    if M<2: return -1
    colmax=np.maximum.accumulate(A,axis=1)
    top=np.maximum.accumulate(np.array([colmax[:i+1,i].max() for i in range(M)]))
    bot=np.maximum.accumulate(A.max(axis=1)[::-1])[::-1]
    return int((top[:-1]+bot[1:]).max())
def main():
    d=sys.stdin.buffer.read().split();M=int(d[0]);N=int(d[1]);K=int(d[2])
    g=np.array(d[3:3+M*N],dtype=np.int64).reshape(M,N)
    g=(g-g.min()).astype(DT)
    print(max(best_split(bands(g,K)),best_split(bands(np.ascontiguousarray(g.T),K))))
main()
