import sys
from collections import Counter
c=Counter(ch for ch in sys.stdin.read().lower() if ch.isalpha())
k=sum(1 for v in c.values() if v==1)
print("YES" if k>=2 and all(k%p for p in range(2,int(k**0.5)+1)) else "NO")
