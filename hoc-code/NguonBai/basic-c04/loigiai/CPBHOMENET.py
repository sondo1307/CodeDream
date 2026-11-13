import sys
from collections import defaultdict
def main():
    t=sys.stdin.read().split()
    n=int(t[0]); s=''.join(t[1:])
    d=defaultdict(int)
    def sec(x): return int(x[0:2])*3600+int(x[2:4])*60+int(x[4:6])
    for i in range(n):
        r=s[32*i:32*i+32]
        dur=sec(r[26:32])-sec(r[20:26])
        d[r[0:10]]+=2*dur; d[r[10:20]]+=dur
    print(max(d.values()))
main()
