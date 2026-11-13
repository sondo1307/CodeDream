import sys
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);s=d[1:1+n]
    cnt={}
    for x in s:cnt[x]=cnt.get(x,0)+1
    tot=0
    for x in s:
        L=len(x);seen=set()
        for i in range(L):
            for j in range(i+1,L+1):seen.add(x[i:j])
        for y in seen:
            c=cnt.get(y)
            if c:tot+=c
        tot-=1
    print(tot)
main()
