import json
ns = [1, 2, 4, 6, 12, 36, 97, 100, 360, 720, 1024, 5040, 7560, 9240, 9973, 9999, 10000]
print(json.dumps([f"{n}\n" for n in ns]))
