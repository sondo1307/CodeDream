import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]));m=int(d[1+n]);b=list(map(int,d[2+n:2+n+m]))
    i=j=0;sa=sb=0;tot=0
    while i<n and j<m:
        if a[i]<b[j]:sa+=a[i];i+=1
        elif a[i]>b[j]:sb+=b[j];j+=1
        else:tot+=max(sa,sb)+a[i];sa=sb=0;i+=1;j+=1
    sa+=sum(a[i:]);sb+=sum(b[j:]);tot+=max(sa,sb)
    print(tot)
main()
