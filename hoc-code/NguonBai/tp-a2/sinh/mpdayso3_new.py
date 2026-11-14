# Sinh test cho mpdayso3_new: in danh sach input dang JSON
import json
T = [(1,1,1,1),(5,5,7,9),(2,1,1,1),(10000,1,10000,10000),(10000,10000,3,4),(8,2,3,1),(12,3,5,2),(10000,2,1,1),(9,3,10000,1),(100,10,6,3),(6,2,1,10000),(9999,9,2,3),(4000,1000,15,5),(30,5,4,0+1),(7,1,2,3)]
inputs = ['%d\n%d\n%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
