# Sinh test cho mpdayso2: in danh sach input dang JSON
import json
T = [(1,1),(1,1000),(10000,1),(10000,10000),(2,20),(1,8),(5,125),(3,3000),(7,40),(10000,8),(9,1500),(12,250),(1,500),(4,4000),(6000,3)]
inputs = ['%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
