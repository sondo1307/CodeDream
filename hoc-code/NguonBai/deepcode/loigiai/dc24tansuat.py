dem = {}
for tu in input().lower().split():
    dem[tu] = dem.get(tu, 0) + 1
for tu, so in dem.items():
    print(f"{tu}: {so}")
