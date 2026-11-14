# Sinh test cho mpdayso1: in danh sach input dang JSON
import json
T = [(1,1),(1,10000),(2,1),(10000,10000),(10000,1),(52,50),(2,10000),(3,7),(100,3),(9999,2),(17,13),(500,500),(1,5),(1234,8),(77,99)]
inputs = ['%d\n%d\n' % t for t in T]
print(json.dumps(inputs))
