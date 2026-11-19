import json
ns = [1, 2, 3, 4, 6, 7, 10, 17, 25, 33, 50, 64, 77, 88, 99, 100]
print(json.dumps([f"{n}\n" for n in ns]))
