import sys
import numpy as np
d = sys.stdin.read().split()
n = int(d[0]); a = list(map(int, d[1:1 + n]))
s = np.zeros(1, dtype=np.float64)
for x in a:
    s = np.concatenate((s, s + x))
v = np.sin(s[1:])
print("%.7f" % float(v.max()))
