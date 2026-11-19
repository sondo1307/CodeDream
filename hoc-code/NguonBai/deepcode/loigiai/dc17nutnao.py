k = int(input())
buttons = []
for i in range(k):
    parts = input().split()
    buttons.append([parts[0], int(parts[1]), int(parts[2]), int(parts[3]),
int(parts[4])])
m = int(input())
for i in range(m):
    px, py = map(int, input().split())
    result = "KHONG CO"
    for name, x, y, w, h in buttons:
        if x <= px < x + w and y <= py < y + h:
            result = name
            break
    print(result)
