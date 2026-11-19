y = int(input().strip())
if y % 400 == 0 or (y % 4 == 0 and y % 100 != 0):
    print("Nam nhuan")
else:
    print("Khong nhuan")
