try:
    dong = input()
except EOFError:
    dong = ""
dem = {}
for tu in dong.split():
    tu = tu.lower()
    dem[tu] = dem.get(tu, 0) + 1
for tu in dem:
    print(tu + ": " + str(dem[tu]))
