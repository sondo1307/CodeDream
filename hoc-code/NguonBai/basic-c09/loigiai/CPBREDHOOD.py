import sys
def main():
    d=sys.stdin.buffer.read().split();p=0;out=[]
    while p+1<len(d):
        w,h=int(d[p]),int(d[p+1]);p+=2
        if w==0 and h==0:break
        n=int(d[p]);p+=1;bad=set()
        for _ in range(n):bad.add((int(d[p]),int(d[p+1])));p+=2
        f=[[0]*(h+1) for _ in range(w+1)]
        for x in range(w+1):
            for y in range(h+1):
                if (x,y) in bad:continue
                if x==0 and y==0:f[x][y]=1;continue
                f[x][y]=(f[x-1][y] if x else 0)+(f[x][y-1] if y else 0)
        out.append(f[w][h])
    print('\n'.join(map(str,out)))
main()
