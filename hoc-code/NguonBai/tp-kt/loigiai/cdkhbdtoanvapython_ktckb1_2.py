import sys
n = int(sys.stdin.read().split()[0])
g1 = n // 10; n %= 10
g2 = n // 5; n %= 5
g3 = n // 2; n %= 2
g4 = n
print(g1, g2, g3, g4)
print(g1 * 100000 + g2 * 70000 + g3 * 40000 + g4 * 25000)
