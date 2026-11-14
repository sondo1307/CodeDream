# Sinh test cho mpdayso5: in danh sach input dang JSON
import json
T = [(1,1),(1,10000),(10000,1),(10000,10000),(6,10),(2,2),(3,4),(100,100),(5000,1),(1,5000),(9999,9998),(42,17),(7,7),(250,3000),(12,1)]
inputs = ['%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
