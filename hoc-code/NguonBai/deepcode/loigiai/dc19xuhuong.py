data = [int(t) for t in input().split()]
up = 0
down = 0
for i in range(1, len(data)):
    if data[i] > data[i - 1]:
        state = "tang"
        up += 1
    elif data[i] < data[i - 1]:
        state = "giam"
        down += 1
    else:
        state = "khong doi"
    print(f"{i}->{i + 1}: {state}")
print(f"Tang: {up}, Giam: {down}")
