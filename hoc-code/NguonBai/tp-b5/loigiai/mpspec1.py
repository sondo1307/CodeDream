import sys
n = int(sys.stdin.read().split()[0])
t = sum(int(c) for c in str(n))
print("YES" if n % t == 0 else "NO")
