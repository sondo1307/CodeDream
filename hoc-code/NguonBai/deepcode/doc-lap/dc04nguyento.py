n = int(input())
ok = n > 1
i = 2
while ok and i * i <= n:
    if n % i == 0:
        ok = False
    i += 1
print("YES" if ok else "NO")
