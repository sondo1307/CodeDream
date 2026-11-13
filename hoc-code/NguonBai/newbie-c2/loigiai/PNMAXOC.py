import sys
d=list(map(int,sys.stdin.buffer.read().split()))
print(max(d[:5],key=lambda v:(d[:5].count(v),v)))
