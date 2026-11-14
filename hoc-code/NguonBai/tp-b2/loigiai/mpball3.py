import sys
n = int(sys.stdin.read().split()[0])
print("DREAM"[(n - 1) % 5])
