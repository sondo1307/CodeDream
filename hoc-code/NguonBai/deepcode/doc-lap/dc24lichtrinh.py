hh, mm = input().strip().split(":")
t = int(hh) * 60 + int(mm)
n = int(input().strip())
def f(m):
    return "%02d:%02d" % (m // 60, m % 60)
for _ in range(n):
    ten = input().strip()
    print(f(t) + "-" + f(t + 7) + " " + ten)
    t += 9
