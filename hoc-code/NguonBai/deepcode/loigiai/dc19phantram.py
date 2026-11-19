n = int(input())
names = []
values = []
for _ in range(n):
    name, v = input().split()
    names.append(name)
    values.append(int(v))
total = sum(values)
for i in range(n):
    print(f"{names[i]}: {values[i] / total * 100:.1f}%")
