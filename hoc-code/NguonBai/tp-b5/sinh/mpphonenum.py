# Sinh test cho mpphonenum: in danh sach input
import json, random
random.seed(164)
T = ['0971-73-0550', '0', '0971730550', '-0-', '---1---', '0-9-8-7-6-5-4-3-2-1', '1' * 1000, '-' * 999 + '5', '012-345-6789',
     '+'.replace('+', '0') + '-' * 10 + '9']
for n in [50, 200, 1000, 999, 600]:
    s = ''.join(random.choice('0123456789-') for _ in range(n - 1)) + random.choice('0123456789')
    T.append(s)
print(json.dumps([t + '\n' for t in T]))
