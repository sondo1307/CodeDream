so_cau = 0
so_cau_hoi = 0
while True:
    cau = input().strip()
    if cau.lower() == "bye":
        break
    so_cau += 1
    if cau.endswith("?"):
        so_cau_hoi += 1
print("So cau:", so_cau)
print("So cau hoi:", so_cau_hoi)
