import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
vals = [1,2,3,4,6,10,19,20,35,100,500,999,1000,random.randint(7,1000),random.randint(500,1000)]
print(vals[k])
