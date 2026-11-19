def tong_uoc(n):
    s = 0
    for i in range(1, n):
        if n % i == 0:
            s += i
    return s


def la_hoan_hao(n):
    return n > 1 and tong_uoc(n) == n


n = int(input().strip())
kq = [str(x) for x in range(1, n + 1) if la_hoan_hao(x)]
print(" ".join(kq) if kq else "Khong co")
