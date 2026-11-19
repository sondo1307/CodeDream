n = int(input())
u = [i for i in range(1, n + 1) if n % i == 0]
print(" ".join(map(str, u)))
print(len(u))
