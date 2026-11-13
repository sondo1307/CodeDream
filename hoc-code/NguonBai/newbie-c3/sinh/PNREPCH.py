import random,sys
r=random.Random(int(sys.argv[1]))
import string
fix='b a Z 0 9 # * ~ x M 5 ! ? @ z'.split()
print(fix[int(sys.argv[1])])
