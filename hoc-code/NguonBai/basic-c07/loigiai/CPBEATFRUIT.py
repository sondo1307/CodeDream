import sys
def main():
    d=sys.stdin.buffer.read().split();p=0
    t=int(d[p]);p+=1;out=[]
    for _ in range(t):
        n=int(d[p]);p+=1
        w=list(map(int,d[p:p+n]));p+=n
        i=0;j=n-1;sa=w[0];sb=w[n-1];best=0
        # An eats w[0..i], Binh eats w[j..n-1], i<j
        if n<2: out.append('0');continue
        while i<j:
            if sa==sb:
                best=i+1+n-j
                i+=1
                if i<j: sa+=w[i]
            elif sa<sb:
                i+=1
                if i<j: sa+=w[i]
            else:
                j-=1
                if i<j: sb+=w[j]
        out.append(str(best))
    print('\n'.join(out))
main()
