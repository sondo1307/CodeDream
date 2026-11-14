# Sinh test cho mpdayso4_new: in danh sach input dang JSON
# Moi test hop le hinh hoc: khoang cach d chia het a va b (4 goc co coc), n = 2(a+b)/d
import json
T = [('1','1',4),('2','2',8),('10000','10000',4),('10000','10000',10000),('96','64',80),('3','5',16),('12','20',16),('100','50',300),('1','2',6),('9','6',10),('1234','766',4000),('5000','5000',20),('9998','2',10000),('60','40',20),('18','12',10)]
inputs = ['%s\n%s\n%d\n' % t for t in T]
print(json.dumps(inputs))
