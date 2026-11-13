import sys
from itertools import combinations
def main():
    idx={}; c=0
    L='abcdefghijklmnopqrstuvwxyz'
    for k in range(1,6):
        for w in combinations(L,k):
            c+=1; idx[''.join(w)]=c
    out=[str(idx.get(w,0)) for w in sys.stdin.read().split()]
    sys.stdout.write('\n'.join(out)+('\n' if out else ''))
main()
