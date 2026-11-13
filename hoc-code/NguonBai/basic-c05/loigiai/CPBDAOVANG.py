import sys
def main():
    d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1]);p=2
    P=[[0]*(n+1) for _ in range(m+1)]
    for i in range(1,m+1):
        row=P[i];up=P[i-1];s=0
        for j in range(1,n+1):
            s+=int(d[p]);p+=1;row[j]=up[j]+s
    q=int(d[p]);p+=1;out=[]
    for _ in range(q):
        x1,x2,y1,y2=int(d[p]),int(d[p+1]),int(d[p+2]),int(d[p+3]);p+=4
        out.append(P[x2][y2]-P[x1-1][y2]-P[x2][y1-1]+P[x1-1][y1-1])
    print('\n'.join(map(str,out)))
main()
