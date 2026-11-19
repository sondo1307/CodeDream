def calculate_average(values):
    if not values:
        return 0
    return sum(values) / len(values)
n = int(input())
values = []
if n > 0:
    values = [int(x) for x in input().split()]
print(f"{calculate_average(values):.2f}")
