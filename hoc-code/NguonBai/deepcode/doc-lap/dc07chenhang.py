import sys
lines = sys.stdin.read().split('\n')
hang = lines[0].split()
k = int(lines[1].strip())
ten = lines[2].strip()
hang.insert(k - 1, ten)
print(*hang)
