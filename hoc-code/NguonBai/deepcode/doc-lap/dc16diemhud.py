import sys
a = sys.stdin.read().split()
score = int(a[0]); lives = int(a[1])
print(f"DIEM: {score:05d} | MANG: {lives}")
