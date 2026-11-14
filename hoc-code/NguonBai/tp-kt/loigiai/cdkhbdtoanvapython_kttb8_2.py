import sys
import math
a = int(sys.stdin.read().split()[0])
dien_tich = a * a + math.pi * (a / 2) * (a / 2) / 2
print("%.2f" % dien_tich)
