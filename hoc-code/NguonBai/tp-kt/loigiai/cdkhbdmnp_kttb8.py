import sys
x, h, a = map(int, sys.stdin.read().split()[:3])
# Theo hình của đề: đáy bé x, đáy lớn x + x/2 (= 1,5x), chiều cao h
dt = (x + x * 1.5) * h / 2 - a * a
print("%.2f" % dt)
