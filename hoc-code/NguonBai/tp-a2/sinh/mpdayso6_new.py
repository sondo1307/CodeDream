# Sinh test cho mpdayso6_new: in danh sach input dang JSON
import json
T = [1,2,3,4,5,6,7,10,99,100,1000,4567,9998,9999,10000]
inputs = ['%d\n' % t for t in T]
print(json.dumps(inputs))
