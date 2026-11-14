import sys
s, d, t = map(int, sys.stdin.read().split()[:3])
# so lon - so be = t - d
hieu = t - d
lon = (s + hieu) // 2
be = s - lon
print(lon)
print(be)
