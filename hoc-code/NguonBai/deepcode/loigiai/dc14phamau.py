r1, g1, b1 = map(int, input().split())
r2, g2, b2 = map(int, input().split())
mix = ((r1 + r2) // 2, (g1 + g2) // 2, (b1 + b2) // 2)
print(mix)
if mix[0] + mix[1] + mix[2] > 382:
    print("Mau sang")
else:
    print("Mau toi")
