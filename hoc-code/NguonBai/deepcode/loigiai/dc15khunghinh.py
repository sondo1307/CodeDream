n, k, T = map(int, input().split())
result = []
for tick in range(T):
    result.append(str((tick // k) % n))
print(" ".join(result))
