import json
vals = [1, 2, 6, 7, 27, 28, 29, 100, 495, 496, 497, 999, 4, 12, 300, 600, 750]
print(json.dumps([f"{v}\n" for v in vals]))
