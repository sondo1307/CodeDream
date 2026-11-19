menu = {"banh mi": 15000, "xoi": 12000, "sua": 8000, "nuoc cam": 10000}
food = input()
if food in menu:
    print(menu[food])
else:
    print("Khong co mon nay")
