so_du = 0
while True:
    phan = input().strip().lower().split()
    if len(phan) == 1 and phan[0] == "thoat":
        print(f"Tam biet! So du cuoi: {so_du}")
        break
    if len(phan) == 1 and phan[0] == "xem":
        print(f"So du: {so_du}")
    elif len(phan) == 2 and phan[0] == "nap":
        x = int(phan[1])
        so_du += x
        print(f"Da nap {x}. So du: {so_du}")
    elif len(phan) == 2 and phan[0] == "rut":
        x = int(phan[1])
        if x > so_du:
            print("Khong du tien!")
        else:
            so_du -= x
            print(f"Da rut {x}. So du: {so_du}")
    else:
        print("Lenh khong hop le")
