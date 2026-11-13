import sys
from math import factorial
from collections import Counter
s=sys.stdin.readline().rstrip('\r\n')
r=factorial(len(s))
for v in Counter(s).values(): r//=factorial(v)
print(r)
