n = int(input())
td = {}
for _ in range(n):
    dong = input().strip()
    tu, _, nghia = dong.partition("=")
    td[tu.strip().lower()] = nghia.strip()
m = int(input())
for _ in range(m):
    q = input().strip().lower()
    print(td.get(q, "Khong tim thay"))
