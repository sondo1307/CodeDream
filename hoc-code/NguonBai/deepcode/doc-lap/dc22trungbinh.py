import sys
data = sys.stdin.read().split()
n = int(data[0])
nums = [int(v) for v in data[1:1 + n]]
avg = sum(nums) / n if n > 0 else 0
print(f"{avg:.2f}")
