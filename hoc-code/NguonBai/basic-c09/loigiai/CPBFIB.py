import sys
def main():
    d=sys.stdin.buffer.read().split();t=int(d[0])
    ln=[1,1];ca=[1,0]
    for i in range(2,46):ln.append(ln[i-2]+ln[i-1]);ca.append(ca[i-2]+ca[i-1])
    out=[]
    for q in range(t):
        n=int(d[1+2*q]);k=int(d[2+2*q]);r=0
        while k>0:
            if k>=ln[n]: r+=ca[n];break
            if n<=1: break
            if k<=ln[n-2]: n-=2
            else: r+=ca[n-2];k-=ln[n-2];n-=1
        out.append(r)
    print('\n'.join(map(str,out)))
main()
