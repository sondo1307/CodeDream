import sys
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0]);k=int(d[1]);s=d[2][:n]
    best=0
    for ch in (97,98):
        l=0;bad=0
        for r in range(len(s)):
            if s[r]!=ch:bad+=1
            while bad>k:
                if s[l]!=ch:bad-=1
                l+=1
            if r-l+1>best:best=r-l+1
    print(best)
main()
