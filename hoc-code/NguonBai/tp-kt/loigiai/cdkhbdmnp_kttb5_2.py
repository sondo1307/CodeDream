import sys
s, a, b, h = map(int, sys.stdin.read().split()[:4])
# a/b * lon + (lon - h) = s  =>  lon = (s + h) * b / (a + b)
lon = (s + h) * b // (a + b)
be = lon - h
print(lon)
print(be)
