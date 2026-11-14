import sys
n = int(sys.stdin.read().split()[0])
s = 0
i = 1
while i * i <= n:
    if n % i == 0:
        s += i
        j = n // i
        if j != i:
            s += j
    i += 1
s -= n  # bo chinh no
if n > 1 and s == n:
    print("YES")
else:
    print("NO")
