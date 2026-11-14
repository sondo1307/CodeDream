import sys
a = int(sys.stdin.read().split()[0])
ten = ['MONDAY', 'TUESDAY', 'WEDNESDAY', 'THURSDAY', 'FRIDAY', 'SATURDAY', 'SUNDAY']
print(ten[a - 2])
