import sys
a = [int(x) for x in sys.stdin.read().split()]
m = max(a)
b = [x for x in a if x < m]
print(max(b) if b else 'Khong co')
