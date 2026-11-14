import sys
a, b = map(int, sys.stdin.read().split()[:2])
du = b - a
t10 = du // 10000
du = du % 10000
t5 = du // 5000
du = du % 5000
t2 = du // 2000
t1 = du % 2000 // 1000
print(t1, t2, t5, t10)
