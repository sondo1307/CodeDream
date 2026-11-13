import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
vals = [1,2,3,4,5,50,92,93,94,100,150,199,200,random.randint(6,200),random.randint(100,200)]
print(vals[k])
