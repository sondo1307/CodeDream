import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
vals = [1,2,3,10,20,21,25,100,500,1000,2500,4999,5000,random.randint(30,5000),random.randint(1000,5000)]
print(vals[k])
