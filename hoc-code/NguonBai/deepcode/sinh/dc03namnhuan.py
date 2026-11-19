import json, random
random.seed(303)
vals = [1, 4, 100, 400, 10000, 9999, 9996, 2023, 2100, 1600, 2400, 1996, 2004, 2019, 800, 300, 3, 9600]
print(json.dumps(['%d\n' % v for v in vals]))
