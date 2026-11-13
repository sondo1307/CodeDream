n = int(input())
a, b = 2, 1  # strings ending not-1, ending 1
for _ in range(n - 1):
    a, b = 2 * (a + b), a
print(a + b)
