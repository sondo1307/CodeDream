n=int(open(0).read());s=0;d=1;lo=1
while lo<=n:
    hi=min(n,lo*10-1);s+=(hi-lo+1)*d;d+=1;lo*=10
print(s)
