import json
ns = [n for n in range(1, 21) if n not in (4, 10)]
print(json.dumps([f"{n}\n" for n in ns]))
