import sys
from collections import Counter
v=sys.stdin.read().split()
print('YES' if max(Counter(v).values())==4 else 'NO')
