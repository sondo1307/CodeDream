import json
ns = [2, 3, 4, 5, 7, 8, 10, 13, 100, 101, 256, 377, 500, 640, 999, 1000]
print(json.dumps([f"{n}\n" for n in ns]))
