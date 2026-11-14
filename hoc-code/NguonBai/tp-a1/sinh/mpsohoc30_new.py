import random, sys
i = int(sys.argv[1]); random.seed(i)
# a chia het cho 11 de ket qua la so tu nhien
fixed = [11, 9999, 22, 110, 9988, 5005, 121, 1100]
a = fixed[i] if i < len(fixed) else 11 * random.randint(1, 909)
print(a)
