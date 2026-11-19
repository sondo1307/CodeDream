import json
ns = [2, 3, 4, 6, 7, 9, 10, 11, 17, 25, 33, 50, 64, 77, 98, 99, 100]
print(json.dumps([f"{n}\n" for n in ns]))
