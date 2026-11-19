dem = 0
tong = 0
while True:
    try:
        line = input().strip()
    except EOFError:
        break
    if not line:
        continue
    x = int(line)
    if x == 0:
        break
    dem += 1
    tong += x
print("So khoan: " + str(dem))
print("Tong: " + str(tong))
