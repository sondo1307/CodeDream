months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun"]
temps = [int(t) for t in input().split()]
hi = max(temps)
print(months[temps.index(hi)], hi)
