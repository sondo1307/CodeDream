import sys
from collections import Counter
s=sys.stdin.readline().strip()
c=sorted(Counter(s).values(),reverse=True)
print(len(s)-sum(c[:2]))
