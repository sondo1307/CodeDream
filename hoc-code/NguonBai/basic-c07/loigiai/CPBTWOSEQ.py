import sys
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);a=d[1:1+n]
    runs=[];c=1
    for i in range(1,n):
        if a[i]==a[i-1]:c+=1
        else:runs.append(c);c=1
    runs.append(c)
    print(max(runs[i]+runs[i+1] for i in range(len(runs)-1)))
main()
