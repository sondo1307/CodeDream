import sys
n, m = map(int, sys.stdin.read().split()[:2])
res = []
for i in range(n, m - 1, -1):
    if i % 15 == 0:
        res.append("FizzBuzz")
    elif i % 3 == 0:
        res.append("Fizz")
    elif i % 5 == 0:
        res.append("Buzz")
    else:
        res.append(str(i))
print(" ".join(res))
