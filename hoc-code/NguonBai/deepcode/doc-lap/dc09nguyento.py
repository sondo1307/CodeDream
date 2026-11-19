def la_nguyen_to(n):
    if n < 2:
        return False
    i = 2
    while i * i <= n:
        if n % i == 0:
            return False
        i += 1
    return True


a = int(input().strip())
b = int(input().strip())
kq = [str(x) for x in range(a, b + 1) if la_nguyen_to(x)]
print(" ".join(kq) if kq else "Khong co")
