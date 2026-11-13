import sys
d=sys.stdin.read().split(); n=int(d[0]); a=sorted(map(int,d[1:1+n]),reverse=True)
print(sum(max(0,x-i) for i,x in enumerate(a)))
