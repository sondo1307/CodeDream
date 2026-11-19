n = int(input())
lich_su = []
for i in range(n):
    dong = input()
    ma, thong_diep = dong.split(" ", 1)
    lich_su.append(ma[:7] + " " + thong_diep)
for i in range(n - 1, -1, -1):
    print(lich_su[i])
