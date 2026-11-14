# Sinh test cho mpvowel
import json, random
random.seed(1)

T = list('aeiou') + list('bcdyzwxqtk')
print(json.dumps([c + '\n' for c in T]))
