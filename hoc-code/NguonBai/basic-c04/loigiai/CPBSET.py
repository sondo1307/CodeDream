import sys
def main():
    t=sys.stdin.buffer.read().split()
    ops=[]; i=0; vals=[]
    while i<len(t):
        o=int(t[i]); i+=1
        if o==0: break
        if o in (1,2,5,6,7,8):
            x=int(t[i]); i+=1; vals.append(x)
        else: x=0
        ops.append((o,x))
    xs=sorted(set(vals)); m=len(xs)
    rk={v:k+1 for k,v in enumerate(xs)}
    tree=[0]*(m+1); pres=[0]*(m+2); total=0
    LOG=1
    while LOG*2<=m: LOG*=2
    def upd(k,d):
        while k<=m: tree[k]+=d; k+=k&-k
    def pref(k):
        s=0
        while k>0: s+=tree[k]; k-=k&-k
        return s
    def kth(c):  # smallest pos with pref>=c
        p=0; b=LOG
        while b:
            if p+b<=m and tree[p+b]<c: p+=b; c-=tree[p]
            b>>=1
        return p+1
    out=[]
    for o,x in ops:
        if o==1:
            k=rk[x]
            if not pres[k]: pres[k]=1; upd(k,1); total+=1
        elif o==2:
            k=rk[x]
            if pres[k]: pres[k]=0; upd(k,-1); total-=1
        elif total==0:
            out.append('empty')
        elif o==3: out.append(str(xs[kth(1)-1]))
        elif o==4: out.append(str(xs[kth(total)-1]))
        else:
            k=rk[x]
            if o==5: c=pref(k)+1
            elif o==6: c=pref(k-1)+1
            elif o==7: c=pref(k-1)
            else: c=pref(k)
            if c<1 or c>total: out.append('no')
            else: out.append(str(xs[kth(c)-1]))
    sys.stdout.write('\n'.join(out)+('\n' if out else ''))
main()
