import json

tests = ["banh mi", "sua", "nuoc cam", "xoi xeo", "banh", "mi", "nuoc", "cam",
         "tra sua", "banh mi thit", "com", "nuoc loc", "kem", "bun cha", "sua chua", "a"]
print(json.dumps([t + "\n" for t in tests]))
